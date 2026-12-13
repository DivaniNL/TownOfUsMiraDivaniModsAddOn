using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Universal;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Universal;

public sealed class MisvoteOptions : AbstractTouModifierOptionGroup<MisvoteModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Misvote", "Misvote");
    public override Color GroupColor => MisvoteModifier.MisvoteColor;
    public override uint GroupPriority => 36;

    [ModdedToggleOption("DivaniMods.Options.Misvote.ProsecutorVotesRandom")]
    public bool ProsecutorVotesRandom { get; set; } = true;
}