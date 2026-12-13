using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Crewmate;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Crewmate;

public sealed class BearTrapOptions : AbstractTouModifierOptionGroup<BearTrapModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.BearTrap", "Bear Trap");
    public override Color GroupColor => BearTrapModifier.BearTrapColor;
    public override uint GroupPriority => 24;

    [ModdedNumberOption("DivaniMods.Options.BearTrap.FreezeDuration", 2f, 10f, 1f, MiraNumberSuffixes.Seconds)]
    public float FreezeDuration { get; set; } = 4f;
}