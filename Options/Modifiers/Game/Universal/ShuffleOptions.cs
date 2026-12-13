using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Universal;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Universal;

public sealed class ShuffleOptions : AbstractTouModifierOptionGroup<ShuffleModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Shuffle", "Shuffle");
    public override Color GroupColor => ShuffleModifier.ShuffleColor;
    public override uint GroupPriority => 37;

    [ModdedNumberOption("DivaniMods.Options.Shuffle.ShuffleUses", 0f, 5f, 1f, MiraNumberSuffixes.None)]
    public float ShuffleUses { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.Shuffle.ShuffleCooldown", 10f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float ShuffleCooldown { get; set; } = 30f;

    [ModdedToggleOption("DivaniMods.Options.Shuffle.ShuffleDeadBodies")]
    public bool ShuffleCorpsesOption { get; set; } = true;

    public bool ShuffleCorpses => ShuffleCorpsesOption;
}