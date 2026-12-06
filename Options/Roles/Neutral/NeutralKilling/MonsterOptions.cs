using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Roles.Neutral.NeutralKilling;

public sealed class MonsterOptions : AbstractOptionGroup<MonsterRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Monster", "Monster");
    public override Color GroupColor => MonsterRole.MonsterColor;

    [ModdedToggleOption("DivaniMods.Options.Monster.CanVent")]
    public bool CanVent { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Monster.DevourAnimVisibleToEveryone")]
    public bool DevourAnimVisibleToEveryone { get; set; }

    [ModdedNumberOption("DivaniMods.Options.Monster.DevourCooldown", 5f, 120f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float DevourCooldown { get; set; } = 20f;

    [ModdedNumberOption("DivaniMods.Options.Monster.DevourCooldownIncreasePerDevour", 0f, 30f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float DevourCooldownIncreasePerDevour { get; set; } = 5f;

    [ModdedNumberOption("DivaniMods.Options.Monster.MaxDevouredPerRound", 0f, 15f, 1f, "0", "∞", MiraNumberSuffixes.None)]
    public float MaxDevouredPerRound { get; set; }
}