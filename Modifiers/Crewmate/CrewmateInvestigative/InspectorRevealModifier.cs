using MiraAPI.Translation;
using TownOfUs.Modifiers;

namespace DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;

public sealed class InspectorRevealModifier(RoleBehaviour role)
    : BaseRevealModifier
{
    public override ChangeRoleResult ChangeRoleResult { get; set; } = ChangeRoleResult.Nothing;
    public override RoleBehaviour? ShownRole { get; set; } = role;

    public override bool RevealRole { get; set; } = true;
    public override bool Visible { get; set; } = true;

}