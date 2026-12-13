using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Neutral.NeutralPassive;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Neutral.NeutralPassive;

public sealed class SniperOptions : AbstractTouModifierOptionGroup<SniperModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Sniper", "Sniper");
    public override Color GroupColor => SniperModifier.SniperColor;
    public override uint GroupPriority => 50;

    [ModdedNumberOption("DivaniMods.Options.Sniper.KillDistanceMultiplier", 1.1f, 2.0f, 0.1f, MiraNumberSuffixes.Multiplier, "0.0")]
    public float KillDistanceMultiplier { get; set; } = 1.5f;
}