using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmateSupport;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateSupport;

public enum MoleVentUsage
{
    Crewmates,
    Anyone,
    Mole
}

public enum MoleVentAvailability
{
    Always,
    MoleAlive,
    MoleDead
}

public enum MoleVentVisibility
{
    Immediate,
    AfterUse,
    AfterNextMeeting
}

public sealed class MoleOptions : AbstractOptionGroup<MoleRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Mole", "Mole");

    [ModdedNumberOption("DivaniMods.Options.Mole.DigCooldown", 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float DigCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Mole.MaxVents", 1, 6, 1, MiraNumberSuffixes.None, "0")]
    public float MaxVents { get; set; } = 4;

    [ModdedToggleOption("DivaniMods.Options.Mole.EarnMoreVents")]
    public bool EarnMoreVents { get; set; }

    [ModdedNumberOption("DivaniMods.Options.Mole.TasksPerVent", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public float TasksPerVent { get; set; } = 3;

    [ModdedNumberOption("DivaniMods.Options.Mole.VentTimeLimit", 1f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float VentTimeLimit { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Mole.VentCooldown", 1f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float VentCooldown { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Mole.VentRoundDuration", 0, 15, 1, MiraNumberSuffixes.None, "0")]
    public float VentRoundDuration { get; set; } = 2;

    public ModdedEnumOption<MoleVentUsage> VentUsage { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mole.VentUsage"), MoleVentUsage.Anyone,
        allowedValues: null,
        values: ["DivaniMods.Options.Mole.VentUsage.Crewmates", "DivaniMods.Options.Mole.VentUsage.Anyone", "DivaniMods.Options.Mole.VentUsage.Mole"]);

    public ModdedEnumOption<MoleVentAvailability> VentAvailability { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mole.VentAvailability"), MoleVentAvailability.Always,
        allowedValues: null,
        values: ["DivaniMods.Options.Mole.VentAvailability.Always", "DivaniMods.Options.Mole.VentAvailability.MoleAlive", "DivaniMods.Options.Mole.VentAvailability.MoleDead"])
    {
        Visible = () => OptionGroupSingleton<MoleOptions>.Instance.VentUsage.Value is not MoleVentUsage.Mole
    };

    public ModdedEnumOption<MoleVentVisibility> VentVisibility { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mole.VentVisibility"), MoleVentVisibility.Immediate,
        allowedValues: null,
        values: ["DivaniMods.Options.Mole.VentVisibility.Immediate", "DivaniMods.Options.Mole.VentVisibility.AfterUse", "DivaniMods.Options.Mole.VentVisibility.AfterNextMeeting"]);

    [ModdedNumberOption("DivaniMods.Options.Mole.DigDelay", 0f, 10f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float DigDelay { get; set; } = 3f;
}