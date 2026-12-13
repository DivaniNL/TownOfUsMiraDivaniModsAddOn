using AmongUs.GameOptions;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using TownOfUs.Modifiers;
using TownOfUs.Utilities;

namespace DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;

public sealed class InspectorPublishedModifier(RoleBehaviour role)
    : BaseRevealModifier
{
    public override ChangeRoleResult ChangeRoleResult { get; set; } = ChangeRoleResult.Nothing;
    public override RoleBehaviour? ShownRole { get; set; } = role;

    public override bool RevealRole { get; set; } = true;
    public override bool Visible { get; set; } = true;

    public override void OnActivate()
    {
        base.OnActivate();

        if (ShownRole == null)
        {
            return;
        }

        SetNewInfo(true, roleTxt: $"{MiraLocaleManager.Get("DivaniMods.Role.Inspector.Notification.Published")}</color>", role2: role);
    }
}