using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUs.Roles.Crewmate;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorPower;

namespace DivaniMods.Options.Roles.Impostor.ImpostorPower;

public enum DisruptorCanSabotage
{
    Always,
    Never,
    WhenSolo,
}

public class DisruptorOptions : AbstractOptionGroup<DisruptorRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Disruptor", "Disruptor");

    public ModdedNumberOption DisruptorSaboCooldownMultiplier { get; set; } =
        new("DivaniMods.Options.Disruptor.SabotageKillCooldownSpeedMultiplier", 2f, 1.1f, 3f, 0.1f,
            MiraNumberSuffixes.Multiplier, "0.00");

    public ModdedToggleOption CanVent { get; } =
        new("DivaniMods.Options.Disruptor.CanVent", true);

    public ModdedEnumOption<DisruptorCanSabotage> CanSabotage { get; } = new(
        "DivaniMods.Options.Disruptor.CanSabotage", DisruptorCanSabotage.WhenSolo,
        allowedValues: null,
        values: ["DivaniMods.Options.Disruptor.SabEnumAlways", "DivaniMods.Options.Disruptor.SabEnumNever", "DivaniMods.Options.Disruptor.SabEnumWhenSolo"]);
}