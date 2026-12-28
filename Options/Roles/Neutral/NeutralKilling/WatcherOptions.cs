using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Neutral.NeutralKilling;

public sealed class WatcherOptions : AbstractOptionGroup<WatcherRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Watcher", "Watcher");

    [ModdedNumberOption("DivaniMods.Options.Watcher.GreenLightMinDuration", 1f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float GreenLightMinDuration { get; set; } = 2f;

    [ModdedNumberOption("DivaniMods.Options.Watcher.GreenLightMaxDuration", 1f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float GreenLightMaxDuration { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Watcher.RedLightDuration", 2f, 8f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float RedLightDuration { get; set; } = 4f;

    [ModdedNumberOption("DivaniMods.Options.Watcher.RedLightGracePeriod", 0f, 1.5f, 0.1f, MiraNumberSuffixes.Seconds)]
    public float RedLightGracePeriod { get; set; } = 0.4f;

    [ModdedNumberOption("DivaniMods.Options.Watcher.RedLightGreenLightLoops", 1, 4, 1, MiraNumberSuffixes.None, "0")]
    public float RedLightGreenLightLoops { get; set; } = 2;

    [ModdedNumberOption("DivaniMods.Options.Watcher.KillCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Watcher.WatchCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float WatchCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Watcher.InitialWatchCharges", 0, 5, 1, MiraNumberSuffixes.None, "0")]
    public float InitialWatchCharges { get; set; }

    [ModdedNumberOption("DivaniMods.Options.Watcher.KillsPerExtraCharge", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public float KillsPerExtraCharge { get; set; } = 3;

    [ModdedToggleOption("DivaniMods.Options.Watcher.InstantKillOnMovement")]
    public bool InstantKillOnMovement { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Watcher.LinkWatchKillCooldown")]
    public bool LinkWatchKillCooldown { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Watcher.KillsDuringLightsCount")]
    public bool KillsDuringLightsCount { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Watcher.GunshotSoundOnDeath")]
    public bool GunshotSoundOnDeath { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Watcher.BlockSabotage")]
    public bool BlockSabotage { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Watcher.DisableEmergencyButton")]
    public bool DisableEmergencyButton { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Watcher.GhostwalkersMustFreeze")]
    public bool GhostwalkersMustFreeze { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Watcher.CanVent")]
    public bool CanVent { get; set; } = true;
}