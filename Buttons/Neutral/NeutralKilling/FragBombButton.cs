using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Neutral.NeutralKilling;
using DivaniMods.Patches;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Buttons;
using UnityEngine;

namespace DivaniMods.Buttons.Neutral.NeutralKilling;

public sealed class FragBombButton : TownOfUsTargetButton<PlayerControl>
{
    public static FragBombButton? Instance { get; private set; }
    private static bool _labelSynced;

    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Frag.Ability.PassFrag");
    public override float Cooldown => 0f;
    public override float InitialCooldown => 0f;
    public override float EffectDuration => 0f;
    public override int MaxUses => 0;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.FragPassButton;
    public override float Distance => 1.5f;
    public override ButtonLocation Location { get; set; } = ButtonLocation.BottomRight;
    public override Color TextOutlineColor => DivaniColors.Frag;
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;

    public override bool Enabled(RoleBehaviour? role)
    {
        Instance = this;
        _labelSynced = false;
        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer == null || localPlayer.Data == null || localPlayer.Data.IsDead) return false;

        return FragBombState.IsHolder(localPlayer.PlayerId) && FragBombState.IsArmed;
    }

    public override PlayerControl? GetTarget()
    {
        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer == null) return null;

        return localPlayer.GetClosestPlayer(true, Distance, true);
    }

    public override void SetOutline(bool active)
    {
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        if (target == null || target.Data == null || target.Data.IsDead || target.Data.Disconnected) return false;

        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer == null || target.PlayerId == localPlayer.PlayerId) return false;

        if (!FragBombState.IsHolder(localPlayer.PlayerId)) return false;
        if (!FragBombState.IsArmed) return false;

        return true;
    }

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        return player?.Data is { IsDead: false } &&
               FragBombState.IsHolder(player.PlayerId) &&
               FragBombState.IsArmed &&
               base.CanUse();
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        var target = Target;
        if (player == null || target == null || !IsTargetValid(target))
        {
            return;
        }

        FragBombState.PlayGivePassSoundLocal();
        RpcPassBomb(player, target.PlayerId, player.PlayerId, 0f, 0f);
        ResetTarget();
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

        if (!_labelSynced)
        {
            _labelSynced = true;
            instance.OverrideName(instance.Name);
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.FragPassBomb)]
    public static void RpcPassBomb(PlayerControl sender, byte targetId, byte immuneId, float duration, float armingDelay)
    {
        FragBombState.PassBomb(sender, targetId, immuneId, duration, armingDelay);
    }
}