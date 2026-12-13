using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmateProtective;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateProtective;

public enum DomesmithVisibility
{
    Domesmith,
    NonImpostor,
    Crewmates,
    Everyone,
}

public sealed class DomesmithOptions : AbstractOptionGroup<DomesmithRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Domesmith", "Domesmith");

    [ModdedNumberOption("DivaniMods.Options.Domesmith.Charges", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float Charges { get; set; } = 2f;

    [ModdedNumberOption("DivaniMods.Options.Domesmith.UsesPerTasks", 0f, 15f, 1f, "0", "Off", MiraNumberSuffixes.None)]
    public float UsesPerTasks { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Domesmith.DomeSize", 0.05f, 1f, 0.05f, MiraNumberSuffixes.Multiplier, "0.00")]
    public float DomeSize { get; set; } = 0.25f;

    [ModdedNumberOption("DivaniMods.Options.Domesmith.PlaceDomeCooldown", 5f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float PlaceDomeCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Domesmith.PlaceDomeDuration", 0f, 10f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float PlaceDomeDuration { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Domesmith.ActiveSeconds", 2f, 30f, 2f, MiraNumberSuffixes.Seconds)]
    public float ActiveSeconds { get; set; } = 10f;

    [ModdedToggleOption("DivaniMods.Options.Domesmith.AllowCrewmateKillsInDome")]
    public bool AllowCrewmateKillsInDome { get; set; }

    public ModdedEnumOption<DomesmithVisibility> SeenBy { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Domesmith.SeenBy"),
        DomesmithVisibility.Domesmith);
}