using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using MiraAPI.Translation;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Neutral.NeutralKilling;
using DivaniMods.Patches;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Buttons;
using UnityEngine;

namespace DivaniMods.Buttons.Neutral.NeutralKilling;

public sealed class FragGiveBombButton : TownOfUsTargetButton<PlayerControl>, IDiseaseableButton
{
    private static bool _cooldownQueued;
    private static bool _bombCountdownOnButton;
    private static bool _giveCooldownRunning;
    private static string? _lastLabel;

    public static FragGiveBombButton? Instance { get; private set; }

    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Frag.Ability.GiveFrag");
    public override float Cooldown => OptionGroupSingleton<FragOptions>.Instance.GiveBombCooldown;

    public override float EffectDuration =>
        FragBombState.IsActive && !FragBombState.IsArmed
            ? Mathf.Max(FragBombState.ArmingDuration, 1f)
            : Mathf.Max(OptionGroupSingleton<FragOptions>.Instance.BombTimer, 1f);
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.FragGiveButton;
    public override float Distance => 1.5f;
    public override ButtonLocation Location { get; set; } = ButtonLocation.BottomRight;
    public override Color TextOutlineColor => DivaniColors.Frag;
    public override BaseKeybind Keybind => Keybinds.TertiaryAction;

    public override bool Enabled(RoleBehaviour? role)
    {
        Instance = this;
        _lastLabel = null;
        ApplyQueuedCooldown();
        return role is FragRole;
    }

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    public override PlayerControl? GetTarget()
    {
        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer == null) return null;

        return localPlayer.GetClosestPlayer(true, Distance, true);
    }

    public override bool CanUse()
    {
        ApplyQueuedCooldown();
        var player = PlayerControl.LocalPlayer;
        return player?.Data is { IsDead: false } &&
               player.Data.Role is FragRole &&
               !FragBombState.IsActive &&
               base.CanUse() &&
               Timer <= 0f;
    }

    public override void ClickHandler()
    {
        if (!CanUse())
        {
            return;
        }

        OnClick();
        Button?.SetDisabled();
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        var target = Target;
        if (player?.Data?.Role is not FragRole || player.Data.IsDead || target == null ||
            !IsTargetValid(target))
        {
            return;
        }

        var delay = UnityEngine.Random.Range(2f, 7f);
        var duration = OptionGroupSingleton<FragOptions>.Instance.BombTimer;
        FragBombState.PlayGivePassSoundLocal();
        FragBombButton.RpcPassBomb(player, target.PlayerId, player.PlayerId, duration, delay);
        ResetTarget();
    }

    public override void SetOutline(bool active)
    {
        if (Target == null) return;
        Target.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(DivaniColors.Frag));
    }

    public static void StartCooldown()
    {
        _cooldownQueued = true;
        ApplyQueuedCooldown();
    }

    public static void UpdateVisuals()
    {
        var instance = Instance;
        if (instance?.Button == null)
        {
            return;
        }

        if (MeetingHud.Instance || ExileController.Instance)
        {
            instance.Button.ToggleVisible(false);
            return;
        }

        ApplyQueuedCooldown();

        var isFrag = PlayerControl.LocalPlayer?.Data?.Role is FragRole;
        if (isFrag && FragBombState.IsActive)
        {
            var statusLabel = MiraLocaleManager.Get(
                FragBombState.IsArmed
                    ? "DivaniMods.Role.Frag.Button.Armed"
                    : "DivaniMods.Role.Frag.Button.Arming");
            SyncLabel(instance, statusLabel);

            _bombCountdownOnButton = true;
            _giveCooldownRunning = false;
            instance.TimerPaused = true;
            instance.EffectActive = true;
            instance.SetTimer(Mathf.Max(0f, FragBombState.GetSecondsUntilExplosionForDisplay()));
            return;
        }

        SyncLabel(instance, instance.Name);

        instance.TimerPaused = false;
        instance.EffectActive = false;
        if (_bombCountdownOnButton)
        {
            _bombCountdownOnButton = false;
            if (!FragBombState.IsActive && !_cooldownQueued && !_giveCooldownRunning)
            {
                instance.SetTimer(0f);
            }
        }

        if (_giveCooldownRunning && instance.Timer <= 0f)
        {
            _giveCooldownRunning = false;
        }
    }

    private static void SyncLabel(FragGiveBombButton instance, string label)
    {
        if (_lastLabel == label)
        {
            return;
        }

        _lastLabel = label;
        instance.OverrideName(label);
    }

    private static void ApplyQueuedCooldown()
    {
        var instance = Instance;
        if (!_cooldownQueued || instance == null)
        {
            return;
        }

        instance.Timer = instance.Cooldown;
        instance.Button?.SetDisabled();
        _cooldownQueued = false;
        _giveCooldownRunning = true;
    }
}