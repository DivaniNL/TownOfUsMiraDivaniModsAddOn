using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;

public enum InspectorInspectableRoles
{
    CrewRoles,
    NonCrewRoles,
    AllRoles,
}

public class InspectorOptions : AbstractOptionGroup<InspectorRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Inspector", "Inspector");

    public ModdedNumberOption InspectsPerMeeting { get; } = new(
        "DivaniMods.Options.Inspector.InspectUsesPerMeeting", 3, 1, 5, 1, MiraNumberSuffixes.None, "0");

    public ModdedToggleOption LockoutOnWrongInspect { get; } =
        new("DivaniMods.Options.Inspector.LockoutOnWrongInspect", true);

    public ModdedNumberOption MaxPublishUses { get; } = new(
        "DivaniMods.Options.Inspector.PublishUses", 2, 1, 5, 1, MiraNumberSuffixes.None, "0");

    public ModdedEnumOption<InspectorInspectableRoles> InspectableRoles { get; } = new(
        "DivaniMods.Options.Inspector.InspectableRoles", InspectorInspectableRoles.AllRoles,
        allowedValues: null,
        values: ["DivaniMods.Options.Inspector.InspectableRolesEnumCrewmate", "DivaniMods.Options.Inspector.InspectableRolesEnumNonCrewmate", "DivaniMods.Options.Inspector.InspectableRolesEnumAll"]);

    public ModdedToggleOption DelayPublishes { get; } =
        new("DivaniMods.Options.Inspector.DelayPublishes", true);
}
