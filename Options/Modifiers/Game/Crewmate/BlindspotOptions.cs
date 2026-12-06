using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Crewmate;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Modifiers.Game.Crewmate;

public sealed class BlindspotOptions : AbstractTouModifierOptionGroup<BlindspotModifier>
{
    public override Func<bool> GroupVisible => () => false;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.Blindspot", "Blindspot");
    public override uint GroupPriority => 25;

    [ModdedNumberOption("DivaniMods.Options.Modifier.Blindspot.Chance", 0f, 100f, 1f, MiraNumberSuffixes.None)]
    public float Chance { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Modifier.Blindspot.Amount", 0f, 5f, 1f, MiraNumberSuffixes.None)]
    public float Amount { get; set; } = 1f;
}