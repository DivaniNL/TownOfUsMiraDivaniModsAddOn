using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralEvil;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Neutral.NeutralEvil;

public sealed class InnocentOptions : AbstractOptionGroup<InnocentRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Innocent", "Innocent");

    [ModdedNumberOption("DivaniMods.Options.Innocent.TauntCooldown", 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float TauntCooldown { get; set; } = 25f;

    [ModdedToggleOption("DivaniMods.Options.Innocent.CanTauntFirstRound")]
    public bool CanTauntFirstRound { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Innocent.TauntedPlayerCanReportBody")]
    public bool TauntedPlayerCanReportBody { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Innocent.TauntBreaksShields")]
    public bool TauntBreaksShields { get; set; } = true;

    public ModdedEnumOption<NeutralEvilWinOutcome> WinOutcome { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Innocent.WinOutcome"),
        NeutralEvilWinOutcome.EndsGame,
        allowedValues: null,
        values: ["DivaniMods.Options.Innocent.WinOutcome.EndsGame", "DivaniMods.Options.Innocent.WinOutcome.KillOnePlayer", "DivaniMods.Options.Innocent.WinOutcome.Nothing"]);
}