using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Universal;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Universal;

public sealed class ArmoredOptions : AbstractTouModifierOptionGroup<ArmoredModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Armored", "Armored");
    public override Color GroupColor => ArmoredModifier.ArmoredColor;
    public override uint GroupPriority => 33;

    [ModdedNumberOption("DivaniMods.Options.Armored.AttacksToSurvive", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float AttacksToSurvive { get; set; } = 1f;
}