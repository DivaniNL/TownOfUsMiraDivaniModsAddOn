using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using MiraAPI.Translation;
using Reactor.Utilities.Extensions;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Neutral.NeutralOutlier;
using DivaniMods.Modules.Duelist;
using DivaniMods.Networking.Neutral.NeutralOutlier;
using DivaniMods.Options.Roles.Neutral.NeutralOutlier;
using DivaniMods.Roles.Neutral.NeutralOutlier;
using TownOfUs.Buttons;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game.Alliance;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Modules.Components;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Neutral.NeutralOutlier;

public sealed class DuelButton : TownOfUsRoleButton<DuelistRole>, IDiseaseableButton
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Duelist.Ability.Duel");
    public override float Cooldown => OptionGroupSingleton<DuelistOptions>.Instance.DuelCooldown;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.DuelistDuelButton;
    public override ButtonLocation Location => ButtonLocation.BottomRight;
    public override Color TextOutlineColor => DuelistRole.DuelistColor;
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is DuelistRole { VictoryPending: false };
    }

    private static bool IsValidTarget(PlayerControl? plr, PlayerControl me) =>
        plr != null && plr.Data != null && !plr.Data.Disconnected && !plr.HasDied()
        && plr.PlayerId != me.PlayerId && !plr.HasModifier<DuelModifier>()
        && !plr.HasModifier<FirstDeadShield>()
        && plr.PlayerId != me.GetModifier<LoverModifier>()?.OtherLover?.PlayerId;

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null || player.Data == null || player.Data.IsDead)
        {
            return false;
        }
        if (player.HasModifier<DuelModifier>())
        {
            return false;
        }
        if (Role != null && Role.VictoryPending)
        {
            return false;
        }
        if (!base.CanUse())
        {
            return false;
        }
        return HasAnyTarget(player) && Timer <= 0;
    }

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    public override void ClickHandler()
    {
        if (!CanUse())
        {
            return;
        }

        var player = PlayerControl.LocalPlayer;
        if (player == null || player.HasModifier<GlitchHackedModifier>() || Minigame.Instance != null)
        {
            return;
        }

        OpenTargetMenu(player);
    }

    protected override void OnClick()
    {
    }

    private void OpenTargetMenu(PlayerControl player)
    {
        var menu = CustomPlayerMenu.Create();
        menu.transform.FindChild("PhoneUI").GetChild(0).GetComponent<SpriteRenderer>().material =
            player.cosmetics.currentBodySprite.BodySprite.material;
        menu.transform.FindChild("PhoneUI").GetChild(1).GetComponent<SpriteRenderer>().material =
            player.cosmetics.currentBodySprite.BodySprite.material;

        menu.Begin(
            target => IsValidTarget(target, player),
            target =>
            {
                menu.ForceClose();
                if (target == null || !IsValidTarget(target, player) ||
                    !DuelManager.TryGetDuelDestinations(player, target, out var duelistDestination, out var targetDestination))
                {
                    return;
                }

                DuelistRpc.RpcStartDuel(
                    player,
                    target.PlayerId,
                    duelistDestination,
                    targetDestination,
                    player.transform.position,
                    target.transform.position);
            });
    }

    private static bool HasAnyTarget(PlayerControl player)
    {
        return PlayerControl.AllPlayerControls.ToArray().Any(x => IsValidTarget(x, player));
    }
}