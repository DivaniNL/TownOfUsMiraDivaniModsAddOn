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
        MiraLocaleManager.Get("DivaniMods.Options.Mosquito.TargetMode"), MosquitoTargetMode.PlayerSelection);

    [ModdedNumberOption("DivaniMods.Options.Mosquito.StingCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float StingCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Mosquito.StingCharges", 0f, 5f, 1f, MiraNumberSuffixes.None)]
    public float StingCharges { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.Mosquito.ChargesPerKill", 0f, 3f, 1f, MiraNumberSuffixes.None)]
    public float ChargesPerKill { get; set; } = 1f;

    [ModdedToggleOption("DivaniMods.Options.Mosquito.AimbotMode")]
    public bool AimbotMode { get; set; } = true;
}