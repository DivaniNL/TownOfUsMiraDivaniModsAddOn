using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmateSupport;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateSupport;

public enum TelecomTargetSelectionOptions
{
    MidRound,
    Meeting
}

public sealed class TelecomOptions : AbstractOptionGroup<TelecomRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Telecom", "Telecom");

    [ModdedToggleOption("DivaniMods.Options.Telecom.Anonymous")]
    public bool Anonymous { get; set; } = true;

    public ModdedEnumOption<TelecomTargetSelectionOptions> TargetSelection { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Telecom.TargetSelection"), TelecomTargetSelectionOptions.MidRound,
        allowedValues: null,
        values: ["DivaniMods.Options.Telecom.TargetSelection.MidRound", "DivaniMods.Options.Telecom.TargetSelection.Meeting"]);

    [ModdedNumberOption("DivaniMods.Options.Telecom.TransmissionDelay", 0f, 10f, 1f, MiraNumberSuffixes.Seconds)]
    public float TransmissionDelay { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Telecom.TransmissionCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float TransmissionCooldown { get; set; } = 25f;
}