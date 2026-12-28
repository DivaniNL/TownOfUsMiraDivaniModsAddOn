using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Neutral.NeutralKilling;

public sealed class ThiefOptions : AbstractOptionGroup<ThiefRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Thief", "Thief");

    [ModdedNumberOption("DivaniMods.Options.Thief.MaxStolenModifiers", 1, 15, 1, MiraNumberSuffixes.None, "0")]
    public float MaxStolenModifiers { get; set; } = 5;

    [ModdedNumberOption("DivaniMods.Options.Thief.KillCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Thief.PickpocketCooldown", 10f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float PickpocketCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Thief.PickpocketDuration", 1f, 10f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float PickpocketDuration { get; set; } = 3f;

    [ModdedToggleOption("DivaniMods.Options.Thief.StealingLoverHeartbreaksVictim")]
    public bool StealingLoverHeartbreaksVictim { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Thief.CanVent")]
    public bool CanVent { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Thief.CanStealAllianceModifiers")]
    public bool CanStealAllianceModifiers { get; set; }
}