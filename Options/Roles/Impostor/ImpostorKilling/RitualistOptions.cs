using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUs.Roles.Crewmate;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorKilling;

namespace DivaniMods.Options.Roles.Impostor.ImpostorKilling;

public class RitualistOptions : AbstractOptionGroup<RitualistRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Ritualist", "Ritualist");

    public ModdedNumberOption RitualUses { get; } = new(
        "Ritual Uses", 3, 1, 15, 1, MiraNumberSuffixes.None, "0");

    public ModdedNumberOption RitualCooldown { get; } =
        new("DivaniMods.Options.Ritualist.RitualCooldown", 25f, 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedToggleOption EliminateCI { get; } =
        new("DivaniMods.Options.Ritualist.CanRitCI", true);
    
    public ModdedToggleOption MoreUses { get; } =
        new("DivaniMods.Options.Ritualist.MoreUses", true);
}