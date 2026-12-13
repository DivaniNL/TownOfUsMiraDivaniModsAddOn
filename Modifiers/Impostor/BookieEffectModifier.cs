using System.Collections.Generic;
using System.Collections;
using DivaniMods.Assets;
using DivaniMods.Modules.Bookie;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using DivaniMods.Buttons.Impostor.ImpostorSupport;
using TMPro;
using TownOfUs.Options.Modifiers.Assailant;
using TownOfUs.Utilities;
using TownOfUs.Utilities.Appearances;
using UnityEngine;

namespace DivaniMods.Modifiers.Impostor;

public enum BookieEffect : ushort
{
    Vision,
    LowerCooldown,
    Hallucinations,
    ReducedVision,
    Drunk,
    ShuffledNames,
    MoreCooldown,
    LightHeadedness,
    ADHD,
    BorrowedSupportAbility,
    SafetyNet,
    Ping,
    Scammed,
}

public sealed class BookieEffectModifier(BookieEffect effect) : BaseModifier
{
    public BookieEffectModifier(int effect, int borrowedSupportAbility) : this((BookieEffect)effect)
    {
        BorrowedSupportAbility = (BookieSupportAbility)borrowedSupportAbility;
    }

    private readonly Dictionary<byte, (string Name, string? AccessibilityLabel, bool NameActive, bool LabelActive)> _nameSnapshots = new();
    private readonly Dictionary<byte, (string Name, string? AccessibilityLabel)> _shuffledLabels = new();
    private SpriteRenderer? _hallucinatedPlayer;
    private Color _hallucinationStartColor;
    private float _hallucinationDuration;
    private float _nextHallucinationTimer;
    private float _nextAudioHallucinationTimer;
    private AudioSource? _fakeFootstepSource;
    private AudioClip? _fakeFootstepClip;
    private AudioSource? _falseEmergencySource;
    private int _fakeFootstepsRemaining;
    private float _nextFakeFootstepTimer;
    private float _lightHeadedShakeDuration;
    private float _adhdToggleTimer;
    private bool _adhdSpeedActive;
    private float _nextPingTimer;
    private int _pingsRemaining;
    private readonly List<ActivePing> _activePings = [];

    public BookieEffect Effect { get; } = effect;
    public bool IsLightHeadedShaking =>
        Effect == BookieEffect.LightHeadedness && _lightHeadedShakeDuration > 0f;
    public bool IsAdhdSpeedActive => Effect == BookieEffect.ADHD && _adhdSpeedActive;
    public BookieSupportAbility BorrowedSupportAbility { get; set; }
    public override bool Unique => false;
    public override string ModifierName => "Bookie Effect";
    public override bool HideOnUi => true;

    public override void OnActivate()
    {
        if (!Player.AmOwner)
        {
            return;
        }

        if (Effect == BookieEffect.BorrowedSupportAbility && BorrowedSupportAbility == BookieSupportAbility.None)
        {
            BorrowedSupportAbility = BookieSupportAbilities.Random();
        }
        else if (Effect == BookieEffect.LightHeadedness)
        {
            _lightHeadedShakeDuration = 0f;
        }
        else if (Effect == BookieEffect.ADHD)
        {
            _adhdToggleTimer = UnityEngine.Random.Range(0.6f, 2f);
        }
        else if (Effect == BookieEffect.Ping)
        {
            _pingsRemaining = 3;
            _nextPingTimer = 0.5f;
        }
        else if (Effect == BookieEffect.Hallucinations)
        {
            _nextHallucinationTimer = UnityEngine.Random.Range(8f, 12f);
            _nextAudioHallucinationTimer = UnityEngine.Random.Range(6f, 10f);
        }
        else if (Effect == BookieEffect.ReducedVision)
        {
            Player.AdjustLighting();
        }

        if (Effect != BookieEffect.ShuffledNames)
        {
            return;
        }

        var players = GetOtherPlayers();
        CaptureNameLabels(players);

        CreateShuffledLabels(players);
    }

    public override void FixedUpdate()
    {
        if (!Player.AmOwner)
        {
            return;
        }

        if (Effect == BookieEffect.LowerCooldown)
        {
            if (Player.HasModifier<BookieEffectModifier>(effect =>
                    effect.Effect == BookieEffect.MoreCooldown))
            {
                return;
            }

            var multiplier = OptionGroupSingleton<OverclockerOptions>.Instance.OverclockMultiplier.Value - 1f;
            foreach (var button in CustomButtonManager.Buttons)
            {
                if (!button.EffectActive && !button.TimerPaused && button is not BookieRollButton)
                {
                    button.DecreaseTimer(Time.deltaTime * multiplier);
                }
            }

            Player.killTimer -= Time.deltaTime * multiplier;
        }
        else if (Effect == BookieEffect.MoreCooldown)
        {
            if (Player.HasModifier<BookieEffectModifier>(effect =>
                    effect.Effect == BookieEffect.LowerCooldown))
            {
                return;
            }

            var multiplier = OptionGroupSingleton<OverclockerOptions>.Instance.UnderclockMultiplier.Value;
            foreach (var button in CustomButtonManager.Buttons)
            {
                if (!button.EffectActive && !button.TimerPaused && button is not BookieRollButton && button.Timer > 0f)
                {
                    button.IncreaseTimer(Time.deltaTime * multiplier);
                }
            }

            if (Player.killTimer > 0f)
            {
                Player.killTimer += Time.deltaTime * multiplier;
            }
        }
        else if (Effect == BookieEffect.ShuffledNames)
        {
            ApplyShuffledLabels();
        }
        else if (Effect == BookieEffect.Hallucinations)
        {
            UpdateHallucinations();
        }
        else if (Effect == BookieEffect.LightHeadedness)
        {
            _lightHeadedShakeDuration = Mathf.Max(0f, _lightHeadedShakeDuration - Time.deltaTime);
        }
        else if (Effect == BookieEffect.ADHD)
        {
            UpdateAdhd();
        }
        else if (Effect == BookieEffect.Ping)
        {
            UpdatePingEffect();
        }
    }

    public override void OnMeetingStart()
    {
        RemoveSelf();
    }

    public override void OnDeath(DeathReason reason)
    {
        RemoveSelf();
    }

    public override void OnDeactivate()
    {
        ClearHallucinations();
        ClearPings();
        RestoreNameLabels();
        if (Effect == BookieEffect.ReducedVision && Player && Player.AmOwner)
        {
            Coroutines.Start(RefreshLightingAfterDeactivation(Player));
        }
    }

    private static IEnumerator RefreshLightingAfterDeactivation(PlayerControl player)
    {
        yield return null;
        if (player)
        {
            player.AdjustLighting();
        }
    }

    public void TriggerLightHeadedShake()
    {
        _lightHeadedShakeDuration = 0.18f;
    }

    private void UpdateAdhd()
    {
        if (MeetingHud.Instance || ExileController.Instance)
        {
            _adhdSpeedActive = false;
            return;
        }

        _adhdToggleTimer -= Time.deltaTime;
        if (_adhdToggleTimer <= 0f)
        {
            _adhdSpeedActive = !_adhdSpeedActive;
            _adhdToggleTimer = _adhdSpeedActive
                ? UnityEngine.Random.Range(0.35f, 0.8f)
                : UnityEngine.Random.Range(1.5f, 4f);
        }

        foreach (var button in CustomButtonManager.Buttons)
        {
            if (UnityEngine.Random.Range(0, 100) != 0 ||
                button is BookieRollButton ||
                button.Button == null || !button.Button.isActiveAndEnabled ||
                button.EffectActive || !button.CanClick())
            {
                continue;
            }

            button.ClickHandler();
        }

        var hud = HudManager.Instance;
        if (hud == null)
        {
            return;
        }

        TryTriggerVanillaButton(hud.KillButton);
        TryTriggerVanillaButton(hud.AbilityButton);
        TryTriggerVanillaButton(hud.SecondaryAbilityButton);
        TryTriggerVanillaButton(hud.ImpostorVentButton);
        TryTriggerVanillaButton(hud.UseButton);
        TryTriggerVanillaButton(hud.PetButton);
    }

    private static void TryTriggerVanillaButton(ActionButton? button)
    {
        if (button == null || UnityEngine.Random.Range(0, 100) != 0 ||
            !button.isActiveAndEnabled || !button.gameObject.activeInHierarchy ||
            button.IsOnCooldown || !button.CanInteract())
        {
            return;
        }

        button.DoClick();
    }

    private void UpdateHallucinations()
    {
        if (MeetingHud.Instance != null || ExileController.Instance != null)
        {
            return;
        }

        UpdateHallucinatedPlayer();
        UpdateFakeFootsteps();

        _nextHallucinationTimer -= Time.deltaTime;
        if (_nextHallucinationTimer <= 0f)
        {
            if (_hallucinatedPlayer == null)
            {
                SpawnHallucinatedPlayer();
            }

            _nextHallucinationTimer = UnityEngine.Random.Range(12f, 20f);
        }

        _nextAudioHallucinationTimer -= Time.deltaTime;
        if (_nextAudioHallucinationTimer <= 0f)
        {
            if (UnityEngine.Random.value < 0.75f)
            {
                StartFakeFootsteps();
            }
            else
            {
                PlayFalseEmergencyCall();
            }

            _nextAudioHallucinationTimer = UnityEngine.Random.Range(14f, 22f);
        }
    }

    private void SpawnHallucinatedPlayer()
    {
        var candidates = PlayerControl.AllPlayerControls.ToArray()
            .Where(player => player && player.Data != null && !player.Data.IsDead &&
                             !player.Data.Disconnected && player.cosmetics?.currentBodySprite?.BodySprite != null &&
                             player.GetAppearanceType() is not (TownOfUsAppearances.Swooper or TownOfUsAppearances.Camouflage))
            .ToArray();

        if (candidates.Length == 0)
        {
            return;
        }

        var source = candidates[UnityEngine.Random.Range(0, candidates.Length)];
        var sourceBody = source.cosmetics?.currentBodySprite?.BodySprite;
        if (sourceBody == null || sourceBody.sprite == null)
        {
            return;
        }

        var direction = UnityEngine.Random.insideUnitCircle.normalized;
        var position = Player.transform.position + new Vector3(direction.x, direction.y, 0f) *
            UnityEngine.Random.Range(2.5f, 4.5f);
        var hallucination = new GameObject("BookieHallucinatedPlayer");
        hallucination.layer = source.gameObject.layer;
        hallucination.transform.position = new Vector3(position.x, position.y, sourceBody.transform.position.z);
        hallucination.transform.localScale = sourceBody.transform.lossyScale;

        _hallucinatedPlayer = hallucination.AddComponent<SpriteRenderer>();
        _hallucinatedPlayer.sprite = sourceBody.sprite;
        _hallucinatedPlayer.sharedMaterial = sourceBody.material;
        _hallucinatedPlayer.flipX = sourceBody.flipX;
        _hallucinatedPlayer.flipY = sourceBody.flipY;
        _hallucinatedPlayer.sortingLayerID = sourceBody.sortingLayerID;
        _hallucinatedPlayer.sortingOrder = sourceBody.sortingOrder + 1;
        _hallucinationStartColor = sourceBody.color;
        _hallucinationStartColor.a *= 0.9f;
        _hallucinatedPlayer.color = _hallucinationStartColor;
        _hallucinationDuration = UnityEngine.Random.Range(1.2f, 2f);
    }

    private void UpdateHallucinatedPlayer()
    {
        if (_hallucinatedPlayer == null)
        {
            return;
        }

        _hallucinationDuration -= Time.deltaTime;
        if (_hallucinationDuration <= 0f)
        {
            UnityEngine.Object.Destroy(_hallucinatedPlayer.gameObject);
            _hallucinatedPlayer = null;
            return;
        }

        var color = _hallucinationStartColor;
        color.a *= Mathf.Clamp01(_hallucinationDuration / 0.5f);
        _hallucinatedPlayer.color = color;
    }

    private void StartFakeFootsteps()
    {
        if (_fakeFootstepsRemaining > 0)
        {
            return;
        }

        _fakeFootstepClip = Player.FootSteps != null ? Player.FootSteps.clip : null;
        if (_fakeFootstepClip != null)
        {
            var direction = UnityEngine.Random.insideUnitCircle.normalized;
            var position = Player.transform.position + new Vector3(direction.x, direction.y, 0f) *
                UnityEngine.Random.Range(2f, 4f);
            var audioObject = new GameObject("BookieHallucinatedFootsteps");
            audioObject.transform.position = position;
            _fakeFootstepSource = audioObject.AddComponent<AudioSource>();
            _fakeFootstepSource.playOnAwake = false;
            _fakeFootstepSource.spatialBlend = 1f;
            _fakeFootstepSource.minDistance = 0.5f;
            _fakeFootstepSource.maxDistance = 6f;
            _fakeFootstepSource.volume = 1f;
            if (SoundManager.Instance != null)
            {
                _fakeFootstepSource.outputAudioMixerGroup = SoundManager.Instance.SfxChannel;
            }
        }

        _fakeFootstepsRemaining = 3;
        _nextFakeFootstepTimer = 0f;
    }

    private void UpdateFakeFootsteps()
    {
        if (_fakeFootstepsRemaining <= 0)
        {
            return;
        }

        _nextFakeFootstepTimer -= Time.deltaTime;
        if (_nextFakeFootstepTimer > 0f)
        {
            return;
        }

        if (_fakeFootstepSource != null && _fakeFootstepClip != null)
        {
            _fakeFootstepSource.PlayOneShot(_fakeFootstepClip, 0.45f);
        }
        else
        {
            Player.PlayStepSound();
        }

        _fakeFootstepsRemaining--;
        _nextFakeFootstepTimer = 0.45f;
        if (_fakeFootstepsRemaining == 0 && _fakeFootstepSource != null)
        {
            UnityEngine.Object.Destroy(_fakeFootstepSource.gameObject, _fakeFootstepClip!.length);
            _fakeFootstepSource = null;
            _fakeFootstepClip = null;
        }
    }

    private void PlayFalseEmergencyCall()
    {
        var stinger = ShipStatus.Instance != null ? ShipStatus.Instance.EmergencyOverlay?.Stinger : null;
        var soundManager = SoundManager.Instance;
        if (stinger == null || soundManager == null)
        {
            return;
        }

        _falseEmergencySource = soundManager.PlaySoundImmediate(
            stinger, false, 0.35f, 1f, soundManager.SfxChannel);
    }

    private void ClearHallucinations()
    {
        if (_hallucinatedPlayer != null)
        {
            UnityEngine.Object.Destroy(_hallucinatedPlayer.gameObject);
            _hallucinatedPlayer = null;
        }

        if (_fakeFootstepSource != null)
        {
            UnityEngine.Object.Destroy(_fakeFootstepSource.gameObject);
            _fakeFootstepSource = null;
        }

        _fakeFootstepsRemaining = 0;
        _fakeFootstepClip = null;
        _nextFakeFootstepTimer = 0f;
        if (_falseEmergencySource != null)
        {
            _falseEmergencySource.Stop();
            _falseEmergencySource = null;
        }
    }

    private void UpdatePingEffect()
    {
        for (var i = _activePings.Count - 1; i >= 0; i--)
        {
            var activePing = _activePings[i];
            activePing.Age += Time.deltaTime;
            if (activePing.Ping == null || activePing.Age >= PingDuration)
            {
                if (activePing.Ping != null)
                {
                    BookiePingSpawner.Reclaim(activePing.Ping);
                }

                _activePings.RemoveAt(i);
                continue;
            }
        }

        if (_pingsRemaining <= 0)
        {
            return;
        }

        _nextPingTimer -= Time.deltaTime;
        if (_nextPingTimer > 0f)
        {
            return;
        }

        SpawnNearbyCrewPings();
        _pingsRemaining--;
        _nextPingTimer = PingInterval;
    }

    private void SpawnNearbyCrewPings()
    {
        foreach (var target in PlayerControl.AllPlayerControls.ToArray())
        {
            if (!target || target.PlayerId == Player.PlayerId || target.Data == null ||
                target.Data.IsDead || target.Data.Disconnected || target.inVent ||
                target.IsImpostorAligned() ||
                target.GetAppearanceType() is TownOfUsAppearances.Swooper or TownOfUsAppearances.Camouflage)
            {
                continue;
            }

            var position = target.GetTruePosition();
            NoisemakerArrow ping;
            try
            {
                ping = BookiePingSpawner.CreateAt(
                    target.transform.position,
                    position,
                    PingDuration);
            }
            catch (InvalidOperationException exception)
            {
                DivaniModsPlugin.Instance?.Log.LogError(
                    $"[Bookie] Could not create a Crowd Counter ping: {exception.Message}");
                _pingsRemaining = 0;
                return;
            }

            _activePings.Add(new ActivePing(ping));
        }
    }

    private void ClearPings()
    {
        foreach (var activePing in _activePings)
        {
            if (activePing.Ping != null)
            {
                BookiePingSpawner.Reclaim(activePing.Ping);
            }
        }

        _activePings.Clear();
        _pingsRemaining = 0;
    }

    private const float PingInterval = 5f;
    private const float PingDuration = 2.5f;

    private sealed class ActivePing(NoisemakerArrow ping)
    {
        public NoisemakerArrow Ping { get; } = ping;
        public float Age { get; set; }
    }

    private List<PlayerControl> GetOtherPlayers()
    {
        return PlayerControl.AllPlayerControls.ToArray()
            .Where(player => player && player.PlayerId != Player.PlayerId && player.Data != null &&
                             !player.Data.Disconnected)
            .ToList();
    }

    private void CaptureNameLabels(IEnumerable<PlayerControl> players)
    {
        foreach (var player in players)
        {
            var nameText = player.cosmetics?.nameText;
            var colorblindText = player.cosmetics?.colorBlindText;
            if (nameText == null)
            {
                continue;
            }

            _nameSnapshots[player.PlayerId] = (
                nameText.text,
                colorblindText != null ? colorblindText.text : null,
                nameText.gameObject.activeSelf,
                colorblindText != null && colorblindText.gameObject.activeSelf);
        }
    }

    private void CreateShuffledLabels(IReadOnlyList<PlayerControl> players)
    {
        if (players.Count < 2)
        {
            return;
        }

        var offset = UnityEngine.Random.Range(1, players.Count);
        for (var i = 0; i < players.Count; i++)
        {
            var targetId = players[i].PlayerId;
            var sourceId = players[(i + offset) % players.Count].PlayerId;
            if (_nameSnapshots.TryGetValue(sourceId, out var source))
            {
                _shuffledLabels[targetId] = (source.Name, source.AccessibilityLabel);
            }
        }
    }

    private void ApplyShuffledLabels()
    {
        foreach (var player in GetOtherPlayers())
        {
            if (!_shuffledLabels.TryGetValue(player.PlayerId, out var labels) ||
                player.cosmetics?.nameText == null)
            {
                continue;
            }

            player.cosmetics.nameText.text = labels.Name;
            if (labels.AccessibilityLabel != null && player.cosmetics.colorBlindText != null)
            {
                player.cosmetics.colorBlindText.text = labels.AccessibilityLabel;
            }
        }
    }

    private void RestoreNameLabels()
    {
        if (!Player.AmOwner)
        {
            return;
        }

        foreach (var player in PlayerControl.AllPlayerControls.ToArray())
        {
            if (!player || !_nameSnapshots.TryGetValue(player.PlayerId, out var snapshot) ||
                player.cosmetics?.nameText == null)
            {
                continue;
            }

            player.cosmetics.nameText.text = snapshot.Name;
            player.cosmetics.nameText.gameObject.SetActive(snapshot.NameActive);
            if (snapshot.AccessibilityLabel != null && player.cosmetics.colorBlindText != null)
            {
                player.cosmetics.colorBlindText.text = snapshot.AccessibilityLabel;
                player.cosmetics.colorBlindText.gameObject.SetActive(snapshot.LabelActive);
            }

            if (player.GetAppearanceType() is TownOfUsAppearances.Swooper or TownOfUsAppearances.Camouflage)
            {
                player.cosmetics.nameText.gameObject.SetActive(false);
                if (player.cosmetics.colorBlindText != null)
                {
                    player.cosmetics.colorBlindText.gameObject.SetActive(false);
                }
            }
        }
    }
}
