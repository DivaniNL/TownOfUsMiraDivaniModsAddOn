using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Universal;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Universal;

public sealed class FragileOptions : AbstractTouModifierOptionGroup<FragileModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Fragile", "Fragile");
    public override Color GroupColor => FragileModifier.FragileColor;
    public override uint GroupPriority => 34;

    [ModdedNumberOption("DivaniMods.Options.Fragile.ChanceToBreak", 0f, 100f, 5f, MiraNumberSuffixes.Percent)]
    public float ChanceToBreak { get; set; } = 100f;
}