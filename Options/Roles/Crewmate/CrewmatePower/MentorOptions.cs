using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmatePower;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Crewmate.CrewmatePower;

public sealed class MentorOptions : AbstractOptionGroup<MentorRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Mentor", "Mentor");

    [ModdedToggleOption("DivaniMods.Options.Mentor.CanTeachCrewKilling")]
    public bool CanTeachCrewKilling { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Mentor.CanTeachCrewPower")]
    public bool CanTeachCrewPower { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Mentor.CanTeachCrewInves")]
    public bool CanTeachCrewInves { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Mentor.NotifyTargetOnAttempt")]
    public bool NotifyTargetOnAttempt { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Mentor.NotifyTargetOfRoleOnAttempt")]
    public bool NotifyTargetOfRoleOnAttempt { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Mentor.CanTeachRoundOne")]
    public bool CanTeachRoundOne { get; set; } = true;

    [ModdedNumberOption("DivaniMods.Options.Mentor.TasksNeededToTeachAgain", 0, 10, 1, MiraNumberSuffixes.None, "0")]
    public float TasksNeededToTeachAgain { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Mentor.CanTeachOnSamePlayerAgain")]
    public bool CanTeachOnSamePlayerAgain { get; set; } = true;

    [ModdedNumberOption("DivaniMods.Options.Mentor.InsomniaRounds", 1, 3, 1, MiraNumberSuffixes.None, "0")]
    public float InsomniaRounds { get; set; } = 1;
}