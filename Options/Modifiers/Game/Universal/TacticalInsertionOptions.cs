using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Universal;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Universal;

public sealed class TacticalInsertionOptions : AbstractTouModifierOptionGroup<TacticalInsertionModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.TacticalInsertion", "Tactical Insertion");
    public override Color GroupColor => TacticalInsertionModifier.TacticalColor;
    public override uint GroupPriority => 38;

    [ModdedNumberOption("DivaniMods.Options.TacticalInsertion.Uses", 1f, 5f, 1f, MiraNumberSuffixes.None)]
    public float Uses { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.TacticalInsertion.Cooldown", 10f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float Cooldown { get; set; } = 25f;
}