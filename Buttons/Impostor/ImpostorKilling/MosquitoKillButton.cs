using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Utilities.Assets;
using DivaniMods.Modifiers.Game.Alliance;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using TownOfUs.Assets;
using TownOfUs.Buttons;
using TownOfUs.Modifiers;
using TownOfUs.Options;
using TownOfUs.Options.Maps;
using TownOfUs.Utilities;
using TownOfUs.Utilities.Appearances;
using UnityEngine;
using TownOfUs.Options.Modifiers.Alliance;

namespace DivaniMods.Buttons.Impostor.ImpostorKilling;

public sealed class MosquitoKillButton : TownOfUsKillRoleButton<MosquitoRole, PlayerControl>, IDiseaseableButton, IKillButton
{
    public override string Name => TranslationController.Instance.GetStringWithDefault(StringNames.KillLabel, "Kill");
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override float Cooldown => PlayerControl.LocalPlayer.GetKillCooldown();
    public override LoadableAsset<Sprite> Sprite => TouAssets.KillSprite;

    public override bool ZeroIsInfinite { get; set; } = true;

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return;
        }

        player.RpcCustomMurder(Target, MeetingCheck.OutsideMeeting);

        var sting = CustomButtonSingleton<MosquitoStingButton>.Instance;
        if (sting != null)
        {
            sting.SetTimer(sting.Cooldown);
        }
    }

    public override void ClickHandler()
    {
        if (!CanClick())
        {
            return;
        }

        OnClick();
        Button?.SetDisabled();
        Timer = Cooldown;
    }

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is MosquitoRole;
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        return base.IsTargetValid(target) && target != null && !target.IsImpostorAligned();
    }

    public override PlayerControl? GetTarget()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return null;
        }

        var generalOptions = OptionGroupSingleton<GeneralOptions>.Instance;
        var sabotageOptions = OptionGroupSingleton<AdvancedSabotageOptions>.Instance;
        var closestPlayer = player.GetClosestLivingPlayer(true, Distance);
        var includeImpostors = generalOptions.FFAImpostorMode ||
                               (player.IsLover() &&
                                OptionGroupSingleton<LoversOptions>.Instance.LoverKillTeammates) ||
                               (sabotageOptions.KillDuringCamoComms &&
                                closestPlayer?.GetAppearanceType() == TownOfUsAppearances.Camouflage);

        if (!OptionGroupSingleton<LoversOptions>.Instance.LoversKillEachOther && player.IsLover())
        {
            return player.GetClosestLivingPlayer(
                includeImpostors,
                Distance,
                false,
                target => !target.IsLover());
        }

        return player.GetClosestLivingPlayer(includeImpostors, Distance, false);
    }
}