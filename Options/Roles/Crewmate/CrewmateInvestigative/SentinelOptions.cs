using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;

public sealed class SentinelOptions : AbstractOptionGroup<SentinelRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Sentinel", "Sentinel");

    [ModdedNumberOption("DivaniMods.Options.Sentinel.MaxBeacons", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public float MaxBeacons { get; set; } = 3;

    [ModdedNumberOption("DivaniMods.Options.Sentinel.PlaceBeaconCooldown", 5f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float PlaceBeaconCooldown { get; set; } = 15f;

    [ModdedNumberOption("DivaniMods.Options.Sentinel.PlaceBeaconDuration", 1f, 10f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float PlaceBeaconDuration { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Sentinel.DisableRoomDuration", 5f, 30f, 1f, MiraNumberSuffixes.Seconds)]
    public float DisableRoomDuration { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Sentinel.DisableRoomCooldown", 5f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float DisableRoomCooldown { get; set; } = 20f;

    [ModdedToggleOption("DivaniMods.Options.Sentinel.ShowRoomActivityInChat")]
    public bool ShowChatReport { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Sentinel.ShowBodiesFoundInBeaconRooms")]
    public bool ShowBodyReport { get; set; } = false;
}