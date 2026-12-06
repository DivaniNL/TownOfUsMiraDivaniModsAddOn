using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralOutlier;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Neutral.NeutralOutlier;

public enum DuelistWinType
{
    WinAlone,
    LeaveInVictory,
}

public enum DuelSpawnType
{
    Close,
    Far,
    Random,
}

public sealed class DuelistOptions : AbstractOptionGroup<DuelistRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Duelist", "Duelist");

    [ModdedNumberOption("DivaniMods.Options.Duelist.DuelCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float DuelCooldown { get; set; } = 40f;

    [ModdedNumberOption("DivaniMods.Options.Duelist.DuelSpeed", 1.00f, 1.50f, 0.05f, MiraNumberSuffixes.Multiplier)]
    public float DuelSpeed { get; set; } = 1.10f;

    [ModdedNumberOption("DivaniMods.Options.Duelist.DuelsToWin", 1f, 10f, 1f, MiraNumberSuffixes.None)]
    public float DuelsToWin { get; set; } = 4f;

    [ModdedNumberOption("DivaniMods.Options.Duelist.DuelsLostToDie", 1f, 10f, 1f, MiraNumberSuffixes.None)]
    public float DuelsLostToDie { get; set; } = 2f;

    public ModdedEnumOption<DuelistWinType> WinType { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Duelist.WinType"), DuelistWinType.WinAlone);

    public ModdedEnumOption<DuelSpawnType> SpawnType { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Duelist.SpawnType"), DuelSpawnType.Close);
}