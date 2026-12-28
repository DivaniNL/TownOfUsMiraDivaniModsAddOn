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
        "DivaniMods.Options.Inspector.InspectUsesPerMeeting", 3f, 1f, 5f, 1f, MiraNumberSuffixes.None);

    public ModdedToggleOption LockoutOnWrongInspect { get; } =
        new("DivaniMods.Options.Inspector.LockoutOnWrongInspect", true);

    public ModdedNumberOption MaxPublishUses { get; } = new(
        "DivaniMods.Options.Inspector.PublishUses", 2f, 1f, 5f, 1f, MiraNumberSuffixes.None);

    public ModdedEnumOption<InspectorInspectableRoles> InspectableRoles { get; } = new(
        "DivaniMods.Options.Inspector.InspectableRoles", InspectorInspectableRoles.AllRoles,
        allowedValues: null,
        values: ["DivaniMods.Options.Inspector.InspectableRolesEnumCrewmate", "DivaniMods.Options.Inspector.InspectableRolesEnumNonCrewmate", "DivaniMods.Options.Inspector.InspectableRolesEnumAll"]);

    public ModdedToggleOption DelayPublishes { get; } =
        new("DivaniMods.Options.Inspector.DelayPublishes", true);
}
