using MiraAPI.GameOptions;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using MiraAPI.Utilities;

namespace DivaniMods.Options;

public enum ClockstopperTriggerMode
{
    AbilityButton = 0,
    TasksCompleted = 1
}

public sealed class ClockstopperAbilityOptions : AbstractOptionGroup
{
    public override string GroupName =>
        MiraLocaleManager.Get("DivaniMods.Role.ClockstopperAbility.Name", "Clockstopper Ability");

    public ModdedToggleOption Enabled { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.Enabled"), true);

    public ModdedEnumOption<ClockstopperTriggerMode> TriggerMode { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.TriggerMode"),
        ClockstopperTriggerMode.AbilityButton);

    // 0 = infinite/unlimited uses
    public ModdedNumberOption MaxCharges { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.MaxCharges"), 3f, 0f, 10f, 1f, MiraNumberSuffixes.None)
    {
        Visible = () => OptionGroupSingleton<ClockstopperAbilityOptions>.Instance.TriggerMode.Value == ClockstopperTriggerMode.AbilityButton
    };

    public ModdedNumberOption StartingCharges { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.StartingCharges"), 1f, 0f, 10f, 1f, MiraNumberSuffixes.None)
    {
        Visible = () => OptionGroupSingleton<ClockstopperAbilityOptions>.Instance.TriggerMode.Value == ClockstopperTriggerMode.AbilityButton
    };

    public ModdedNumberOption TasksPerTrigger { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.TasksPerTrigger"), 2f, 1f, 10f, 1f, MiraNumberSuffixes.None)
    {
        Visible = () => OptionGroupSingleton<ClockstopperAbilityOptions>.Instance.TriggerMode.Value == ClockstopperTriggerMode.TasksCompleted
    };

    public ModdedToggleOption ResetNeutralBenign { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.ResetNeutralBenign"), false);

    public ModdedToggleOption ResetNeutralEvil { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.ResetNeutralEvil"), true);

    public ModdedToggleOption ResetNeutralKilling { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.ResetNeutralKilling"), true);

    public ModdedToggleOption ResetNeutralOutlier { get; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Clockstopper.ResetNeutralOutlier"), true);
}
