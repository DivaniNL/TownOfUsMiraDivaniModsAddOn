using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Roles.Crewmate;
using MiraAPI.Translation;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;

public class ChameleonOptions : AbstractOptionGroup<ChameleonRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Chameleon", "Chameleon");

    public ModdedNumberOption MaxCamouflages { get; } = new(
        "DivaniMods.Options.Chameleon.Uses", 10f, 0f, 15f, 1f, MiraNumberSuffixes.None, "0", true);

    public ModdedNumberOption CamouflageCooldown { get; } = new(
        "DivaniMods.Options.Chameleon.Cooldown", 20f, 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedNumberOption CamouflageDuration { get; } = new(
        "DivaniMods.Options.Chameleon.Duration", 15f, 2.5f, 60f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedNumberOption CamouflageSpeedBoost { get; } = new(
        "DivaniMods.Options.Chameleon.SpeedBoost", 1.25f, 1.1f, 2f, 0.05f, MiraNumberSuffixes.Multiplier, "0.00");

    public ModdedToggleOption CanVent { get; } =
        new("DivaniMods.Options.Chameleon.CanVent", true);

    public ModdedToggleOption TaskUses { get; } =
        new("DivaniMods.Options.Chameleon.TaskUses", true);
}