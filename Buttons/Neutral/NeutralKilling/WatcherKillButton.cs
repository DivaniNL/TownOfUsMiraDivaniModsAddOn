using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Modules.Watcher;
using DivaniMods.Options.Roles.Neutral.NeutralKilling;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Buttons;
using TownOfUs.Modifiers;
using TownOfUs.Options.Modifiers.Alliance;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Neutral.NeutralKilling;

public sealed class WatcherKillButton : TownOfUsKillRoleButton<WatcherRole, PlayerControl>, IDiseaseableButton, IKillButton
{
    public override string Name => TranslationController.Instance.GetStringWithDefault(StringNames.KillLabel, "Kill");
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => WatcherRole.WatcherColor;
    public override float Cooldown => OptionGroupSingleton<WatcherOptions>.Instance.KillCooldown;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.WatcherKillButton;

    public override bool ZeroIsInfinite { get; set; } = true;

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    public override bool CanUse()
    {
        if (OptionGroupSingleton<WatcherOptions>.Instance.LinkWatchKillCooldown
            && WatcherLightSystem.IsActive)
        {
            return false;
        }

        return base.CanUse();
    }

    public override PlayerControl? GetTarget()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return null;
        }

        if (!OptionGroupSingleton<LoversOptions>.Instance.LoversKillEachOther && player.IsLover())
        {
            return player.GetClosestLivingPlayer(true, Distance, false, x => !x.IsLover());
        }

        return player.GetClosestLivingPlayer(true, Distance);
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        if (target == null)
        {
            return false;
        }

        if (!OptionGroupSingleton<WatcherOptions>.Instance.LinkWatchKillCooldown)
        {
            return base.IsTargetValid(target);
        }

        return base.IsTargetValid(target) && !WatcherLightSystem.IsPlayerWatched(target.PlayerId);
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        var target = Target;
        if (player == null || target == null || !IsTargetValid(target))
        {
            return;
        }

        if (WatcherLightSystem.IsActive)
        {
            WatcherLightSystem.RegisterManualKill(target.PlayerId);
        }

        player.RpcCustomMurder(target);

        if (OptionGroupSingleton<WatcherOptions>.Instance.LinkWatchKillCooldown)
        {
            var watchButton = CustomButtonSingleton<WatcherWatchButton>.Instance;
            watchButton?.SetTimer(watchButton.Cooldown);
        }
    }
}