using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmateSupport;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Crewmate.CrewmateSupport;

public sealed class PortalmakerOptions : AbstractOptionGroup<PortalmakerRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Portalmaker", "Portalmaker");

    [ModdedNumberOption("DivaniMods.Options.Portalmaker.PlacePortalCooldown", 10f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float PlacePortalCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Portalmaker.PlacePortalDuration", 1f, 10f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float PlacePortalDuration { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Portalmaker.UsePortalCooldown", 5f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float UsePortalCooldown { get; set; } = 10f;

    [ModdedToggleOption("DivaniMods.Options.Portalmaker.EnableAfterFirstMeeting")]
    public bool EnableAfterFirstMeeting { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Portalmaker.PortalmakerDirectTeleport")]
    public bool PortalmakerDirectTeleport { get; set; } = true;
}