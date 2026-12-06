using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorConcealing;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Impostor.ImpostorConcealing;

public sealed class CunctatorOptions : AbstractOptionGroup<CunctatorRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Cunctator", "Cunctator");

    [ModdedNumberOption("DivaniMods.Options.Cunctator.BodyDelay", 1f, 30f, 1f, MiraNumberSuffixes.Seconds)]
    public float BodyDelay { get; set; } = 10f;
}