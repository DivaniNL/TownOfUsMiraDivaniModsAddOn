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

    [ModdedNumberOption("DivaniMods.Options.Mentor.TasksNeededToTeachAgain", 0f, 10f, 1f, MiraNumberSuffixes.None)]
    public float TasksNeededToTeachAgain { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Mentor.CanTeachOnSamePlayerAgain")]
    public bool CanTeachOnSamePlayerAgain { get; set; } = true;

    [ModdedNumberOption("DivaniMods.Options.Mentor.InsomniaRounds", 1f, 3f, 1f, MiraNumberSuffixes.None)]
    public float InsomniaRounds { get; set; } = 1f;
}