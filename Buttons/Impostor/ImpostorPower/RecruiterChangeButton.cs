using System.Linq;
using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Roles;
using MiraAPI.Utilities.Assets;
using MiraAPI.Translation;
using Reactor.Utilities.Extensions;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Impostor.ImpostorPower;
using DivaniMods.Roles.Impostor.ImpostorPower;
using TownOfUs.Assets;
using TownOfUs.Buttons;
using TownOfUs.Extensions;
using TownOfUs.Modules;
using TownOfUs.Modules.Components;
using TownOfUs.Roles;
using TownOfUs.Roles.Impostor;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Impostor.ImpostorPower;

public sealed class RecruiterChangeButton : TownOfUsRoleButton<RecruiterRole>
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Recruiter.Ability.ChangeRole");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override float Cooldown => 0.01f;
    public override ButtonLocation Location => ButtonLocation.BottomLeft;
    public override LoadableAsset<Sprite> Sprite => TouImpAssets.TraitorSelect;

    public override bool ZeroIsInfinite { get; set; } = true;

    public override bool Enabled(RoleBehaviour? role)
    {
        return base.Enabled(role) &&
               OptionGroupSingleton<RecruiterOptions>.Instance.RecruiterCanChangeRole &&
               Role.HasRecruited;
    }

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
        var blocked = GetUnavailableRoles();
        Role.ChosenRoles.RemoveAll(role => blocked.Contains((ushort)role.Role));

        if (Role.ChosenRoles.Count == 0)
        {
            BuildChoices(blocked);
        }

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

    private List<ushort> GetUnavailableRoles()
    {
        var blocked = new List<ushort>();

        foreach (var customRole in CustomRoleManager.AllRoles.Where(r => r is ICustomRole))
        {
            if (customRole is not ICustomRole { Team: ModdedRoleTeams.Crewmate } touRole)
            {
                continue;
            }

            if (touRole.GetCount() is not int cap || cap == 0)
            {
                continue;
            }

            var aliveWithRole = PlayerControl.AllPlayerControls.ToArray()
                .Count(p => p != null && p.Data?.Role != null && p.Data.Role.Role == customRole.Role &&
                            !p.HasDied() && p != PlayerControl.LocalPlayer);

            if (aliveWithRole >= cap)
            {
                blocked.Add((ushort)customRole.Role);
            }
        }

        return blocked;
    }

    private void BuildChoices(List<ushort> blocked)
    {
        foreach (var customRole in CustomRoleManager.AllRoles.Where(r => r is ICustomRole))
        {
            if (customRole is not ICustomRole { Team: ModdedRoleTeams.Crewmate } touRole)
            {
                continue;
            }

            if (blocked.Contains((ushort)customRole.Role))
            {
                continue;
            }

            Role.ChosenRoles.Add(customRole);
        }
    }

    private void ShowNoRolesNotification()
    {
        var colorHex = ColorUtility.ToHtmlStringRGB(TownOfUsColors.Impostor);
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            $"<b><color=#{colorHex}>{MiraLocaleManager.Get("DivaniMods.Role.Recruiter.Notification.NoRolesAvailable")}</color></b>",
            Color.white,
            new Vector3(0f, 1f, -20f),
            spr: DivaniAssets.RecruiterIcon.LoadAsset());
    }

}