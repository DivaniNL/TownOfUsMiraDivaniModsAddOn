using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUs.Roles.Crewmate;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorKilling;

namespace DivaniMods.Options.Roles.Impostor.ImpostorKilling;

public enum RitualistRitualDeathType
{
    InMeeting,
    DuringRound
}

public class RitualistOptions : AbstractOptionGroup<RitualistRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Ritualist", "Ritualist");

    public ModdedNumberOption MaxEliminations { get; } = new(
        "DivaniMods.Options.Ritualist.MaxEliminations", 3f, 1f, 15f, 1f, MiraNumberSuffixes.None)
    {
        Visible = () => OptionGroupSingleton<RitualistOptions>.Instance.DeathType.Value == RitualistRitualDeathType.InMeeting
    };

    public ModdedNumberOption RitualCooldown { get; } =
        new("DivaniMods.Options.Ritualist.RitualCooldown", 25f, 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedNumberOption CooldownIncrease { get; } =
        new("DivaniMods.Options.Ritualist.CooldownIncrease", 15f, 5f, 30f, 2.5f, MiraNumberSuffixes.Seconds);

    public ModdedEnumOption<RitualistRitualDeathType> DeathType { get; } = new(
        "DivaniMods.Options.Ritualist.RitualDeathType", RitualistRitualDeathType.DuringRound,
        allowedValues: null,
        values: ["DivaniMods.Options.Ritualist.RitualDeathTypeEnumInMeeting", "DivaniMods.Options.Ritualist.RitualDeathTypeEnumInRound"]);

    public ModdedToggleOption EliminateCI { get; } =
        new("DivaniMods.Options.Ritualist.CanRitCI", true);
}