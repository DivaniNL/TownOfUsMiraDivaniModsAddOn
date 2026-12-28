using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorPower;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Impostor.ImpostorPower;

public sealed class SummonerOptions : AbstractOptionGroup<SummonerRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Summoner", "Summoner");

    [ModdedNumberOption("DivaniMods.Options.Summoner.KillsRequiredForSummon", 1f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float KillsRequiredForSummon { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Summoner.RevenantKillCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float RevenantKillCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Summoner.RevenantVentCooldown", 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float RevenantVentCooldown { get; set; } = 20f;

    [ModdedNumberOption("DivaniMods.Options.Summoner.RevenantMaxVentTime", 2f, 30f, 1f, MiraNumberSuffixes.Seconds)]
    public float RevenantMaxVentTime { get; set; } = 10f;

    [ModdedToggleOption("DivaniMods.Options.Summoner.RevenantSeesRoles")]
    public bool RevenantSeesRoles { get; set; }
}