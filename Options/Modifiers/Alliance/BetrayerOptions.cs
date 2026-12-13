using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Alliance;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Alliance;

public sealed class BetrayerOptions : AbstractTouModifierOptionGroup<BetrayerModifier>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Betrayer", "Betrayer");
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override Color GroupColor => BetrayerModifier.BetrayerColor;
    public override uint GroupPriority => 13;

    [ModdedToggleOption("DivaniMods.Options.Betrayer.CanSabotage")]
    public bool CanSabotage { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Betrayer.HasImpostorVision")]
    public bool HasImpostorVision { get; set; } = true;

    [ModdedNumberOption("DivaniMods.Options.Betrayer.KillCooldown", 0f, 60f, 1f, MiraNumberSuffixes.Seconds)]
    public float KillCooldown { get; set; } = 17f;

    [ModdedNumberOption("DivaniMods.Options.Betrayer.RevealAtPlayersLeftDuoImp", 3f, 15f, 1f, MiraNumberSuffixes.None)]
    public float RevealAtPlayersLeftDuoImp { get; set; } = 5f;

    [ModdedNumberOption("DivaniMods.Options.Betrayer.RevealAtPlayersLeftMultiImp", 3f, 15f, 1f, MiraNumberSuffixes.None)]
    public float RevealAtPlayersLeftMultiImp { get; set; } = 8f;
}