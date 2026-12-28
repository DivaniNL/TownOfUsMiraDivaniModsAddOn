using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using TownOfUs.Modules.Localization;
using TownOfUs.Roles.Crewmate;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateSupport;

public enum ClockstopperTriggerMode
{
    AbilityButton = 0,
    TasksCompleted = 1
}

public sealed class ClockstopperAbilityOptions : AbstractOptionGroup<TimeLordRole>
{
    public override string GroupName =>
        MiraLocaleManager.Get("DivaniMods.Role.ClockstopperAbility.Name", "Clockstopper Ability");
    public override Color GroupColor => new Color32(175, 138, 162, 255);
    [ModdedToggleOption("DivaniMods.Options.Clockstopper.Enabled")]
    public bool Enabled { get; set; } = true;

    public ModdedEnumOption<ClockstopperTriggerMode> TriggerMode { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.TriggerMode"),
        ClockstopperTriggerMode.AbilityButton);

    [ModdedNumberOption("DivaniMods.Options.Clockstopper.MaxCharges", 0f, 10f, 1f, "0", "∞", MiraNumberSuffixes.None)]
    public float MaxCharges { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Clockstopper.StartingCharges", 0f, 10f, 1f, MiraNumberSuffixes.None)]
    public float StartingCharges { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.Clockstopper.TasksPerTrigger", 1f, 10f, 1f, MiraNumberSuffixes.None)]
    public float TasksPerTrigger { get; set; } = 2f;

    [ModdedToggleOption("DivaniMods.Options.Clockstopper.ResetNeutralBenign")]
    public bool ResetNeutralBenign { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Clockstopper.ResetNeutralEvil")]
    public bool ResetNeutralEvil { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Clockstopper.ResetNeutralKilling")]
    public bool ResetNeutralKilling { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Clockstopper.ResetNeutralOutlier")]
    public bool ResetNeutralOutlier { get; set; } = true;
}
