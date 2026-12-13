using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Universal;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Universal;

public enum MementoRevealMode
{
    Role,
    Alignment,
    Faction,
}

public sealed class MementoOptions : AbstractTouModifierOptionGroup<MementoModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Memento", "Memento");
    public override Color GroupColor => MementoModifier.MementoColor;
    public override uint GroupPriority => 35;

    public ModdedEnumOption<MementoRevealMode> RevealMode { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Memento.RevealMode"), MementoRevealMode.Role);

    [ModdedToggleOption("DivaniMods.Options.Memento.ShowHeldModifiers")]
    public bool ShowHeldModifiers { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Memento.ShowIfEjected")]
    public bool ShowIfEjected { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Memento.PreventBaitPairing")]
    public bool PreventBaitPairing { get; set; }
}