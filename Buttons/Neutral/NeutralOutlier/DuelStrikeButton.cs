using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using MiraAPI.Translation;
using Reactor.Utilities.Extensions;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Neutral.NeutralOutlier;
using DivaniMods.Modules.Duelist;
using DivaniMods.Networking.Neutral.NeutralOutlier;
using DivaniMods.Roles.Neutral.NeutralOutlier;
using TownOfUs.Assets;
using TownOfUs.Buttons;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Neutral.NeutralOutlier;

public sealed class DuelStrikeButton : TownOfUsTargetButton<PlayerControl>, IKillButton, IDiseaseableButton
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Duelist.Ability.Strike");
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => DuelistRole.DuelistColor;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.DuelStrikeButton;
    public override bool ZeroIsInfinite { get; set; } = true;
    public override float Cooldown => 0f;
    public override float InitialCooldown => 0f;

    public override bool Enabled(RoleBehaviour? role)
    {
        var lp = PlayerControl.LocalPlayer;
        return lp != null && !lp.HasDied() && lp.HasModifier<DuelModifier>();
    }

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    public override PlayerControl? GetTarget()
    {
        var lp = PlayerControl.LocalPlayer;
        if (lp == null || !lp.TryGetModifier<DuelModifier>(out var mod))
        {
            return null;
        }

        var opponent = MiscUtils.PlayerById(mod.OpponentId);
        return opponent != null && IsTargetValid(opponent) ? opponent : null;
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        if (target == null || target.HasDied())
        {
            return false;
        }

        var lp = PlayerControl.LocalPlayer;
        if (lp != null && lp.TryGetModifier<DuelModifier>(out var mod))
        {
            return target.PlayerId == mod.OpponentId &&
                   Vector2.Distance(lp.GetTruePosition(), target.GetTruePosition()) <= Distance;
        }

        return false;
    }

    public override void SetOutline(bool active)
    {
        var player = PlayerControl.LocalPlayer;
        if (Target != null && player != null && !player.HasDied())
        {
            Target.cosmetics.currentBodySprite.BodySprite.SetOutline(
                active ? DuelistRole.DuelistColor : null);
        }
    }

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        return player != null &&
               !player.HasDied() &&
               !HudManager.Instance.Chat.IsOpenOrOpening &&
               !MeetingHud.Instance &&
               player.CanMove &&
               !DuelManager.HasStruck(player.PlayerId) &&
               !DuelManager.IsResolved(player.PlayerId) &&
               Target != null &&
               Timer <= 0f;
    }

    public override void ClickHandler()
    {
        if (!CanClick())
        {
            return;
        }

        OnClick();
        Timer = Cooldown;
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        var target = Target;
        if (player != null && target != null &&
            !DuelManager.HasStruck(player.PlayerId) &&
            !DuelManager.IsResolved(player.PlayerId))
        {
            DuelistRpc.RpcDuelStrike(player, target.PlayerId);
        }
    }
}