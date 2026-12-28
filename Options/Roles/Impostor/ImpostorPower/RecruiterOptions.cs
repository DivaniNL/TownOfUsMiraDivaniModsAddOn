using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorPower;
using TownOfUs.Extensions;
using TownOfUs.Modules.Localization;
using TownOfUs.Roles;

namespace DivaniMods.Options.Roles.Impostor.ImpostorPower;

public sealed class RecruiterOptions : AbstractOptionGroup<RecruiterRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Recruiter", "Recruiter");

    [ModdedToggleOption("DivaniMods.Options.Recruiter.RecruitedBecomesAssassin")]
    public bool RecruitedBecomesAssassin { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Recruiter.RecruiterCanChangeRole")]
    public bool RecruiterCanChangeRole { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Recruiter.RemoveExistingRoles")]
    public bool RemoveExistingRoles { get; set; } = true;

    public ModdedEnumOption<CacheRoleGuess> RecruitGuess { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Recruiter.RecruitGuess"),
        CacheRoleGuess.ActiveRole,
        allowedValues: null,
        values: ["DivaniMods.Options.Recruiter.RecruitGuess.OriginalRole", "DivaniMods.Options.Recruiter.RecruitGuess.NewRole", "DivaniMods.Options.Recruiter.RecruitGuess.OriginalOrNewRole"]);
}