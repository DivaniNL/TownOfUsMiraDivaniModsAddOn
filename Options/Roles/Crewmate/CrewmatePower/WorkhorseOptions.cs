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

    [ModdedNumberOption("DivaniMods.Options.Workhorse.ExtraLongTasks", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float ExtraLongTasks { get; set; } = 2f;

    [ModdedNumberOption("DivaniMods.Options.Workhorse.ExtraShortTasks", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float ExtraShortTasks { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Workhorse.ExtraCommonTasks", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float ExtraCommonTasks { get; set; } = 1f;

    [ModdedToggleOption("DivaniMods.Options.Workhorse.NotifyEvilsOnFirstList")]
    public bool NotifyEvilsOnFirstList { get; set; } = true;

    [ModdedNumberOption("DivaniMods.Options.Workhorse.ExtraTasksLeftWhenRevealed", 1f, 15f, 1f, MiraNumberSuffixes.None)]
    public float ExtraTasksLeftWhenRevealed { get; set; } = 2f;

    [ModdedToggleOption("DivaniMods.Options.Workhorse.ContinuesGame")]
    public bool ContinuesGame { get; set; }
}