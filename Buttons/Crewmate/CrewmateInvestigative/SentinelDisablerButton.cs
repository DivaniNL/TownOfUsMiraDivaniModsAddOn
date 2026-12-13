using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Buttons;
using UnityEngine;

namespace DivaniMods.Buttons.Crewmate.CrewmateInvestigative;

public sealed class SentinelDisablerButton : TownOfUsRoleButton<SentinelRole>
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Sentinel.Ability.DisableRoom", "Disable Room");
    public override float Cooldown => 0f;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.SentinelDisableButton;
    public override ButtonLocation Location => ButtonLocation.BottomRight;
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => DivaniColors.Sentinel;

    public override bool Enabled(RoleBehaviour? role) => role is SentinelRole;

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        if (MeetingHud.Instance || ExileController.Instance)
        {
            return;
        }

        var hudActive = HudManager.Instance.UseButton.isActiveAndEnabled
                        || HudManager.Instance.PetButton.isActiveAndEnabled;
        Button?.gameObject.SetActive(hudActive && SentinelDisablerManager.CanOpenMap(PlayerControl.LocalPlayer));
    }

    public override bool CanUse()
    {
        return SentinelDisablerManager.CanOpenMap(PlayerControl.LocalPlayer) && base.CanUse();
    }

    protected override void OnClick()
    {
        if (!SentinelDisablerManager.CanOpenMap(PlayerControl.LocalPlayer))
        {
            return;
        }

        HudManager.Instance.ToggleMapVisible(new MapOptions { Mode = MapOptions.Modes.Normal });
    }
}
