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
        "Ritual Uses", 3f, 1f, 15f, 1f, MiraNumberSuffixes.None);

    public ModdedNumberOption RitualCooldown { get; } =
        new("DivaniMods.Options.Ritualist.RitualCooldown", 25f, 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds);
    
    public ModdedNumberOption RitualDelay { get; } =
        new("RitualDelay", 2.5f, 1f, 10f, 0.5f, MiraNumberSuffixes.Seconds);

    public ModdedToggleOption EliminateCI { get; } =
        new("DivaniMods.Options.Ritualist.CanRitCI", true);
    
    public ModdedToggleOption MoreUses { get; } =
        new("Get More Uses From Kills", true);
}