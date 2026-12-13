using System;
using System.Collections;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Options.Roles.Impostor.ImpostorSupport;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.Hud;
using MiraAPI.Patches.Stubs;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using Reactor.Utilities.Attributes;
using Reactor.Utilities.Extensions;
using TMPro;
using TownOfUs.Assets;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Modules.Bookie;

[RegisterInIl2Cpp]
public sealed class BookieWheelMinigame(IntPtr cppPtr) : Minigame(cppPtr)
{
    private const float SpinSeconds = 5f;
    private const int Laps = 3;
    private const float IconSize = 2.8f;
    private const float CardRadius = 1.85f;

    private static readonly Color Background = new Color32(24, 0, 0, 215);
    public Transform RolesHolder = null!;
    public GameObject CardTemplate = null!;
    public TextMeshPro StatusText = null!;
    public TextMeshPro EffectName = null!;
    public TextMeshPro EffectKind = null!;
    public SpriteRenderer EffectIcon = null!;
    public GameObject RedRing = null!;
    public GameObject WarpRing = null!;

    private readonly List<GameObject> _selections = [];
    private List<BookieEffect> _slots = [];
    private Action<BookieEffect> _onPicked = _ => { };
    private bool _safetyNetActive;
    private int _lit = -1;

    private void Awake()
    {
        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Awake called");
        RolesHolder = transform.FindChild("Roles");
        CardTemplate = transform.FindChild("RoleCardHolder")?.gameObject;
        if (CardTemplate != null)
        {
            CardTemplate.SetActive(false);
        }

        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] RolesHolder: {RolesHolder != null}, CardTemplate: {CardTemplate != null}");

        var status = transform.FindChild("Status");
        if (status != null)
        {
            StatusText = status.GetComponent<TextMeshPro>();
            EffectName = status.FindChild("RoleName")?.GetComponent<TextMeshPro>();
            EffectKind = status.FindChild("RoleTeam")?.GetComponent<TextMeshPro>();
            EffectIcon = status.FindChild("RoleImage")?.GetComponent<SpriteRenderer>();
            RedRing = status.FindChild("RoleRing")?.gameObject;
            WarpRing = status.FindChild("RingWarp")?.gameObject;
        }

        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Status: {status != null}, StatusText: {StatusText != null}, EffectName: {EffectName != null}, EffectKind: {EffectKind != null}, EffectIcon: {EffectIcon != null}, RedRing: {RedRing != null}, WarpRing: {WarpRing != null}");

        var font = HudManager.Instance?.TaskPanel?.taskText;
        if (font != null)
        {
            foreach (var text in new[] { StatusText, EffectName, EffectKind })
            {
                if (text != null)
                {
                    text.font = font.font;
                    text.fontMaterial = font.fontMaterial;
                    text.gameObject.SetActive(false);
                }
            }
        }

        if (StatusText != null)
            StatusText.text = MiraLocaleManager.Get("DivaniMods.Role.Bookie.Ability.SpinWheel", "Spin the Wheel");
        if (EffectIcon != null) EffectIcon.gameObject.SetActive(false);
        if (RedRing != null) RedRing.SetActive(false);
        if (WarpRing != null) WarpRing.SetActive(false);
    }

    public static BookieWheelMinigame Create()
    {
        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Creating wheel minigame...");
        var prefab = TouAssets.AltRoleSelectionGame.LoadAsset();
        if (prefab == null)
        {
            DivaniModsPlugin.Instance?.Log.LogError("[Bookie] AltRoleSelectionGame prefab not found!");
            return null!;
        }

        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Prefab loaded, instantiating...");
        var gameObject = Instantiate(prefab, HudManager.Instance?.transform);
        if (gameObject == null)
        {
            DivaniModsPlugin.Instance?.Log.LogError("[Bookie] Failed to instantiate prefab!");
            return null!;
        }

        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] GameObject created: {gameObject.name}, active: {gameObject.activeInHierarchy}");

        var existingMinigame = gameObject.GetComponent<Minigame>();
        if (existingMinigame != null)
        {
            DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Destroying existing Minigame component...");
            existingMinigame.DestroyImmediate();
        }
        gameObject.SetActive(false);

        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Adding BookieWheelMinigame component...");
        var wheel = gameObject.AddComponent<BookieWheelMinigame>();
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Wheel minigame created: {wheel != null}, Instance: {Minigame.Instance != null}");
        return wheel;
    }

    [HideFromIl2Cpp]
    public void Open(List<BookieEffect> slots, Action<BookieEffect> onPicked, bool safetyNetActive = false)
    {
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Open called with {slots?.Count ?? 0} slots");
        if (this == null || gameObject == null)
        {
            DivaniModsPlugin.Instance?.Log.LogError("[Bookie] Minigame not properly created!");
            return;
        }

        _slots = slots;
        _onPicked = onPicked;
        _safetyNetActive = safetyNetActive;

        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Starting CoOpen coroutine...");
        Coroutines.Start(CoOpen(this));
    }

    private static IEnumerator CoOpen(BookieWheelMinigame minigame)
    {
        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] CoOpen: started");
        float waitTime = 0f;
        while (ExileController.Instance && waitTime < 10f)
        {
            if (LobbyBehaviour.Instance != null || ShipStatus.Instance == null)
            {
                break;
            }

            yield return new WaitForSeconds(0.65f);
            waitTime += 0.65f;
            DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoOpen: waiting for ExileController... ({waitTime:F1}s)");
        }
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoOpen: ExileController done (waitTime={waitTime:F1}s)");

        var local = PlayerControl.LocalPlayer;
        if (LobbyBehaviour.Instance != null || ShipStatus.Instance == null || MeetingHud.Instance != null ||
            local == null || local.Data == null || local.Data.IsDead)
        {
            DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] CoOpen: invalid state, destroying");
            if (minigame != null && minigame.gameObject != null)
            {
                Destroy(minigame.gameObject);
            }
            yield break;
        }

        if (ExileController.Instance)
        {
            DivaniModsPlugin.Instance?.Log.LogWarning("[Bookie] ExileController still active after 10s, proceeding anyway");
        }

        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] CoOpen: activating minigame...");
        if (minigame != null && minigame.gameObject != null)
        {
            DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoOpen: Setting GameObject active: {minigame.gameObject.name}");
            minigame.gameObject.SetActive(true);
            DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoOpen: GameObject active: {minigame.gameObject.activeInHierarchy}");
            DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] CoOpen: Calling Setup()...");
            minigame.Setup();
        }
        else
        {
            DivaniModsPlugin.Instance?.Log.LogError("[Bookie] CoOpen: Minigame or gameObject is null!");
        }
    }

    public override void Close()
    {
        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Close called");
        if (HudManager.InstanceExists)
        {
            HudManager.Instance.StartCoroutine(HudManager.Instance.CoFadeFullScreen(Background, Color.clear));
        }
        MinigameStubs.Close(this);
    }

    private void Setup()
    {
        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Setup() called");
        if (HudManager.InstanceExists)
        {
            HudManager.Instance.StartCoroutine(HudManager.Instance.CoFadeFullScreen(Color.clear, Background));
        }
        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Setup: fade started");

        if (StatusText != null) StatusText.gameObject.SetActive(true);
        if (EffectName != null) EffectName.gameObject.SetActive(true);
        if (EffectKind != null) EffectKind.gameObject.SetActive(true);
        if (EffectIcon != null) EffectIcon.gameObject.SetActive(true);
        if (RedRing != null) RedRing.SetActive(true);
        if (WarpRing != null) WarpRing.SetActive(true);

        if (_slots == null || _slots.Count == 0 || RolesHolder == null || CardTemplate == null)
        {
            DivaniModsPlugin.Instance?.Log.LogError("[Bookie] Wheel slots or card template are unavailable!");
            Close();
            return;
        }

        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Creating {_slots.Count} cards...");
        var finalSize = 0.5f - (_slots.Count / 2 + 1) * 0.015f;
        for (var i = 0; i < _slots.Count; i++)
        {
            CreateCard(i, finalSize);
        }

        TransType = TransitionType.None;
        base.Begin(null);

        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Starting spin coroutine...");
        Coroutines.Start(CoSpin());
    }

    private void CreateCard(int index, float finalSize)
    {
        var effect = _slots[index];
        var holder = Instantiate(CardTemplate, RolesHolder);
        var card = holder.transform.GetChild(0);
        var nameText = card.GetChild(0).GetComponent<TextMeshPro>();
        var icon = card.GetChild(1).GetComponent<SpriteRenderer>();
        var kindText = card.GetChild(2).GetComponent<TextMeshPro>();
        var selection = card.GetChild(3).gameObject;

        foreach (var collider in card.GetComponentsInChildren<Collider2D>(true))
        {
            collider.enabled = false;
        }

        var angle = 2f * Mathf.PI / _slots.Count * index;
        holder.transform.localPosition = new Vector3(CardRadius * Mathf.Cos(angle), 0.1f + CardRadius * Mathf.Sin(angle), -1f);
        holder.name = effect + " Slot";

        nameText.text = EffectLabel(effect);
        nameText.color = Color.white;
        kindText.text = KindLabel(effect);
        kindText.color = Color.white;
        var effectIcon = BookieWheelSlots.GetIcon(effect).LoadAsset() ?? DivaniAssets.BookieIcon.LoadAsset();
        icon.sprite = effectIcon;
        icon.color = Color.white;
        icon.SetSizeLimit(IconSize);

        selection.SetActive(false);
        _selections.Add(selection);

        card.localScale = Vector3.one * finalSize;
        holder.SetActive(true);
    }

    private void Highlight(int index)
    {
        if (_lit >= 0)
        {
            _selections[_lit].SetActive(false);
        }

        _lit = index;
        _selections[index].SetActive(true);

        var effect = _slots[index];
        EffectName.text = EffectLabel(effect);
        EffectName.color = Color.white;
        EffectKind.text = KindLabel(effect);
        EffectKind.color = Color.white;
        var effectIcon = BookieWheelSlots.GetIcon(effect).LoadAsset() ?? DivaniAssets.BookieIcon.LoadAsset();
        EffectIcon.sprite = effectIcon;
        EffectIcon.color = Color.white;
        EffectIcon.SetSizeLimit(IconSize);
    }

    [HideFromIl2Cpp]
    private IEnumerator CoSpin()
    {
        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] CoSpin: starting spin");
        yield return new WaitForSeconds(0.6f);

        var winner = UnityEngine.Random.RandomRangeInt(0, _slots.Count);
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoSpin: winner index {winner}, effect {_slots[winner]}");
        yield return CoSpinTo(winner, SpinSeconds, Laps);
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoSpin: CoSpinTo returned, interrupted={Interrupted()}");
        if (Interrupted())
        {
            DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] CoSpin: interrupted after spin, breaking");
            yield break;
        }

        var wonEffect = _slots[winner];
        if (_safetyNetActive && !BookieWheelSlots.IsBuff(wonEffect))
        {
            if (StatusText != null)
            {
                StatusText.text = MiraLocaleManager.Get(
                    "DivaniMods.Role.Bookie.SafetyNet.Reroll",
                    "Safety Net! Rerolling to a positive effect...");
            }

            yield return new WaitForSeconds(0.6f);
            if (Interrupted())
            {
                yield break;
            }

            var positiveIndices = new List<int>();
            for (var i = 0; i < _slots.Count; i++)
            {
                if (BookieWheelSlots.IsBuff(_slots[i]))
                {
                    positiveIndices.Add(i);
                }
            }

            if (positiveIndices.Count == 0)
            {
                DivaniModsPlugin.Instance?.Log.LogError(
                    "[Bookie] Safety Net was active, but the wheel contained no positive effects.");
                Close();
                yield break;
            }

            winner = positiveIndices[UnityEngine.Random.Range(0, positiveIndices.Count)];
            yield return CoSpinTo(winner, SpinSeconds, Laps);
            if (Interrupted())
            {
                yield break;
            }

            wonEffect = _slots[winner];
        }

        yield return new WaitForSeconds(1.2f);
        if (Interrupted())
        {
            yield break;
        }

        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoSpin: invoking callback with effect {wonEffect}");
        _onPicked(wonEffect);
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoSpin: callback returned, closing");

        Close();
    }

    [HideFromIl2Cpp]
    private IEnumerator CoSpinTo(int winner, float duration, int laps)
    {
        var count = _slots.Count;
        var total = laps * count + winner;
        var last = -1;

        for (var elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            if (Interrupted())
            {
                DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoSpinTo: interrupted at elapsed={elapsed:F2}s");
                yield break;
            }

            var progress = elapsed / duration;
            var index = (int)(total * (1f - Mathf.Pow(1f - progress, 3f))) % count;
            if (index != last)
            {
                Highlight(index);
                last = index;
            }

            yield return null;
        }

        if (!Interrupted())
        {
            Highlight(winner);
        }
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] CoSpinTo: completed spin to winner={winner}");
    }

    private bool Interrupted()
    {
        if (!this)
        {
            DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Interrupted: !this");
            return true;
        }

        var local = PlayerControl.LocalPlayer;
        var shipStatus = ShipStatus.Instance != null;
        var lobbyBehaviour = LobbyBehaviour.Instance == null;
        var meetingHud = !MeetingHud.Instance;
        var localExists = local != null;
        var localData = local?.Data != null;
        var localAlive = local?.Data?.IsDead == false;

        if (shipStatus && lobbyBehaviour && meetingHud && localExists && localData && localAlive)
        {
            return false;
        }

        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Interrupted: shipStatus={shipStatus}, lobbyBehaviour={lobbyBehaviour}, meetingHud={meetingHud}, localExists={localExists}, localData={localData}, localAlive={localAlive}");
        Close();
        return true;
    }

    private static string EffectLabel(BookieEffect effect) =>
        MiraLocaleManager.Get($"DivaniMods.Role.Bookie.Effect.{effect}");

    private static string KindLabel(BookieEffect effect) =>
        MiraLocaleManager.Get(BookieWheelSlots.IsBuff(effect)
            ? "DivaniMods.Role.Bookie.Effect.Buff"
            : "DivaniMods.Role.Bookie.Effect.Debuff");
}
