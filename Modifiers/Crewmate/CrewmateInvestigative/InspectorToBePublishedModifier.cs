using MiraAPI.Modifiers;
using MiraAPI.Translation;
using TownOfUs.Modifiers;

namespace DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;

public sealed class InspectorToBePublishedModifier(ushort roleId)
    : BaseModifier
{
    public ushort publishRoleId { get; set; } = roleId;
}