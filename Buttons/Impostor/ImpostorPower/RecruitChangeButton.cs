using System.Linq;
using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities.Assets;
using Reactor.Utilities.Extensions;
using MiraAPI.Translation;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Impostor.ImpostorPower;
using DivaniMods.Roles.Impostor.ImpostorPower;
using TownOfUs.Assets;
using TownOfUs.Buttons;
using TownOfUs.Extensions;
using TownOfUs.Modules;
using TownOfUs.Modules.Components;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Impostor.ImpostorPower;

public sealed class RecruitChangeButton : TownOfUsRoleButton<RecruitRole>
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Recruit.Ability.ChangeRole");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => DivaniColors.Recruit;
    public override float Cooldown => 0.01f;
    public override ButtonLocation Location => ButtonLocation.BottomLeft;
    public override LoadableAsset<Sprite> Sprite => TouImpAssets.TraitorSelect;

    public override bool ZeroIsInfinite { get; set; } = true;

    public override void ClickHandler()
    {
        if (!CanClick() || Minigame.Instance || PlayerControl.LocalPlayer.HasDied())
        {
            return;
        }

        OnClick();
    }

    protected override void OnClick()
    {
        Role.ChosenRoles.Clear();
        var choices = RecruiterRole.GetSelectableImpostorRoles(Role.Player);
        choices.Shuffle();
        Role.ChosenRoles.AddRange(choices.Take(3));

        if (Role.ChosenRoles.Count == 0)
        {
            ShowNoRolesNotification();
            return;
        }

        var menu = TraitorSelectionMinigame.Create();
        menu.Open(Role.ChosenRoles, role =>
        {
            if (role != null)
            {
                Role.SelectedRole = role;
                Role.UpdateRole();
                menu.Close();
            }
        });
    }

    private void ShowNoRolesNotification()
    {
        var colorHex = ColorUtility.ToHtmlStringRGB(DivaniColors.Recruit);
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            $"<b><color=#{colorHex}>{MiraLocaleManager.Get("DivaniMods.Role.Recruit.Notification.NoRolesAvailable")}</color></b>",
            Color.white,
            new Vector3(0f, 1f, -20f),
            spr: DivaniAssets.RecruitIcon.LoadAsset());
    }

}