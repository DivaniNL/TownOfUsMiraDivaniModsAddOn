using System;
using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using DivaniMods.Modifiers.Game.Crewmate;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Crewmate;

public sealed class BloodyOptions : AbstractTouModifierOptionGroup<BloodyModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;

    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Bloody", "Bloody");

    public override Color GroupColor => BloodyModifier.ModifierUiColor;

    public override uint GroupPriority => 26;

    public ModdedEnumOption<BloodyPrintMode> FootprintMode { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Bloody.FootprintMode"),
        BloodyPrintMode.Distance);

    [ModdedNumberOption("DivaniMods.Options.Bloody.FootprintIntervalDistance", 0.25f, 3f, 0.5f, MiraNumberSuffixes.None)]
    public float FootprintIntervalDistance { get; set; } = 0.5f;

    [ModdedNumberOption("DivaniMods.Options.Bloody.FootprintIntervalTime", 0.5f, 6f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float FootprintIntervalTime { get; set; } = 4f;

    public float FootprintInterval =>
        FootprintMode.Value is BloodyPrintMode.Distance
            ? FootprintIntervalDistance
            : FootprintIntervalTime;

    [ModdedNumberOption("DivaniMods.Options.Bloody.FootprintSize", 1f, 10f, 1f, MiraNumberSuffixes.Multiplier)]
    public float FootprintSize { get; set; } = 4f;

    [ModdedNumberOption("DivaniMods.Options.Bloody.SingleFootprintFade", 1f, 15f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float SingleFootprintFadeSeconds { get; set; } = 4f;

    [ModdedNumberOption("DivaniMods.Options.Bloody.FootprintDuration", 1f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float KillerTrailDurationSeconds { get; set; } = 4f;

    [ModdedToggleOption("DivaniMods.Options.Bloody.ShowFootprintVent")]
    public bool ShowFootprintVent { get; set; }
}

public enum BloodyPrintMode
{
    Distance,
    Time
}