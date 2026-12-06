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

    [ModdedNumberOption("DivaniMods.Options.Mole.MaxVents", 1f, 6f, 1f, MiraNumberSuffixes.None)]
    public float MaxVents { get; set; } = 4f;

    [ModdedToggleOption("DivaniMods.Options.Mole.EarnMoreVents")]
    public bool EarnMoreVents { get; set; }

    [ModdedNumberOption("DivaniMods.Options.Mole.TasksPerVent", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float TasksPerVent { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Mole.VentTimeLimit", 1f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float VentTimeLimit { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Mole.VentCooldown", 1f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float VentCooldown { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Mole.VentRoundDuration", 0f, 15f, 1f, "0", "∞", MiraNumberSuffixes.None)]
    public float VentRoundDuration { get; set; } = 2f;

    public ModdedEnumOption<MoleVentUsage> VentUsage { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mole.VentUsage"), MoleVentUsage.Anyone);

    public ModdedEnumOption<MoleVentVisibility> VentVisibility { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mole.VentVisibility"), MoleVentVisibility.Immediate);

    [ModdedNumberOption("DivaniMods.Options.Mole.DigDelay", 0f, 10f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float DigDelay { get; set; } = 3f;
}