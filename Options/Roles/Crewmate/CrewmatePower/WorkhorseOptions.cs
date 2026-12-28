using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmatePower;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Crewmate.CrewmatePower;

public sealed class WorkhorseOptions : AbstractOptionGroup<WorkhorseRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Workhorse", "Workhorse");

    [ModdedNumberOption("DivaniMods.Options.Workhorse.ExtraLongTasks", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public float ExtraLongTasks { get; set; } = 2;

    [ModdedNumberOption("DivaniMods.Options.Workhorse.ExtraShortTasks", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public float ExtraShortTasks { get; set; } = 3;

    [ModdedNumberOption("DivaniMods.Options.Workhorse.ExtraCommonTasks", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public float ExtraCommonTasks { get; set; } = 1;

    [ModdedToggleOption("DivaniMods.Options.Workhorse.NotifyEvilsOnFirstList")]
    public bool NotifyEvilsOnFirstList { get; set; } = true;

    [ModdedNumberOption("DivaniMods.Options.Workhorse.ExtraTasksLeftWhenRevealed", 1, 15, 1, MiraNumberSuffixes.None, "0")]
    public float ExtraTasksLeftWhenRevealed { get; set; } = 2;

    [ModdedToggleOption("DivaniMods.Options.Workhorse.ContinuesGame")]
    public bool ContinuesGame { get; set; }
}