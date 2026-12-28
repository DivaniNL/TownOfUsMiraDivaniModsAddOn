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

    [ModdedNumberOption("DivaniMods.Options.Opportunist.VotesNeeded", 2f, 20f, 1f, MiraNumberSuffixes.None, "0")]
    public float VotesNeeded { get; set; } = 15f;

    [ModdedNumberOption("DivaniMods.Options.Opportunist.MaxVotesPerMeeting", 1f, 10f, 1f, MiraNumberSuffixes.None, "0")]
    public float MaxVotesPerMeeting { get; set; } = 5f;

    [ModdedToggleOption("DivaniMods.Options.Opportunist.CanUseWildcard")]
    public bool CanUseWildcard { get; set; }

    public ModdedEnumOption<NeutralEvilWinOutcome> WinOutcome { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Opportunist.WinOutcome"),
        NeutralEvilWinOutcome.EndsGame,
        allowedValues: null,
        values: ["DivaniMods.Options.Opportunist.WinOutcome.EndsGame", "DivaniMods.Options.Opportunist.WinOutcome.KillOnePlayer", "DivaniMods.Options.Opportunist.WinOutcome.Nothing"]);
}