using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Roles.Crewmate;
using MiraAPI.Translation;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;

public class DecryptorOptions : AbstractOptionGroup<DecryptorRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Decryptor", "Decryptor");

    public ModdedNumberOption TasksPerLetter { get; } = new(
        "DivaniMods.Options.Decryptor.TasksPerLetter", 1, 1, 3, 1, MiraNumberSuffixes.None, "0");

    public ModdedToggleOption AlertImpostors { get; } =
        new("DivaniMods.Options.Decryptor.AlertImpostors", true);

    public ModdedToggleOption AlertNeutrals { get; } =
        new("DivaniMods.Options.Decryptor.AlertNeutrals", true);

    public ModdedNumberOption LettersForAlert { get; } = new(
        "DivaniMods.Options.Decryptor.LettersForAlert", 3, 1, 10, 1, MiraNumberSuffixes.None, "0")
    {
        Visible = () => OptionGroupSingleton<DecryptorOptions>.Instance.AlertImpostors ||
            OptionGroupSingleton<DecryptorOptions>.Instance.AlertNeutrals
    };

    public ModdedNumberOption PlayersPerLetter { get; } = new(
        "DivaniMods.Options.Decryptor.PlayersPerLetter", 4, 1, 10, 1, MiraNumberSuffixes.None, "0.#");

    public ModdedNumberOption ExtraShortTasks { get; } = new(
        "DivaniMods.Options.Decryptor.ExtraShortTasks", 3, 0, 5, 1, MiraNumberSuffixes.None, "0");

    public ModdedNumberOption ExtraLongTasks { get; } = new(
        "DivaniMods.Options.Decryptor.ExtraLongTasks", 2, 0, 5, 1, MiraNumberSuffixes.None, "0");
}
