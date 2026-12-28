using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralEvil;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Neutral.NeutralEvil;

public sealed class OpportunistOptions : AbstractOptionGroup<OpportunistRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Opportunist", "Opportunist");

    [ModdedNumberOption("DivaniMods.Options.Opportunist.VotesNeeded", 2, 20, 1, MiraNumberSuffixes.None, "0")]
    public int VotesNeeded { get; set; } = 15;

    [ModdedNumberOption("DivaniMods.Options.Opportunist.MaxVotesPerMeeting", 1, 10, 1, MiraNumberSuffixes.None, "0")]
    public int MaxVotesPerMeeting { get; set; } = 5;

    [ModdedToggleOption("DivaniMods.Options.Opportunist.CanUseWildcard")]
    public bool CanUseWildcard { get; set; }

    public ModdedEnumOption<NeutralEvilWinOutcome> WinOutcome { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Opportunist.WinOutcome"),
        NeutralEvilWinOutcome.EndsGame,
        allowedValues: null,
        values: ["DivaniMods.Options.Opportunist.WinOutcome.EndsGame", "DivaniMods.Options.Opportunist.WinOutcome.KillOnePlayer", "DivaniMods.Options.Opportunist.WinOutcome.Nothing"]);
}