using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Impostor.ImpostorKilling;

public enum MosquitoTargetMode
{
    Furthest,
    PlayerSelection,
}

public sealed class MosquitoOptions : AbstractOptionGroup<MosquitoRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Mosquito", "Mosquito");

    public ModdedEnumOption<MosquitoTargetMode> TargetMode { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mosquito.TargetMode"), MosquitoTargetMode.PlayerSelection,
        allowedValues: null,
        values: ["DivaniMods.Options.Mosquito.TargetMode.Furthest", "DivaniMods.Options.Mosquito.TargetMode.SelectionTablet"]);

    [ModdedNumberOption("DivaniMods.Options.Mosquito.StingCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float StingCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Mosquito.StingCharges", 0, 5, 1, MiraNumberSuffixes.None, "0")]
    public float StingCharges { get; set; } = 1;

    [ModdedNumberOption("DivaniMods.Options.Mosquito.ChargesPerKill", 0, 3, 1, MiraNumberSuffixes.None, "0")]
    public float ChargesPerKill { get; set; } = 1;

    [ModdedToggleOption("DivaniMods.Options.Mosquito.AimbotMode")]
    public bool AimbotMode { get; set; } = true;
}