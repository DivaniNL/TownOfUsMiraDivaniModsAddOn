using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Game.Universal;
using TownOfUs.Modules.Localization;
using UnityEngine;

namespace DivaniMods.Options.Modifiers.Game.Universal;

public enum UAVRevealMode
{
    Constant,
    Sweeping,
}

public sealed class UAVOptions : AbstractTouModifierOptionGroup<UAVModifier>
{
    public override Func<bool> GroupVisible => () => RoleOptions.IsClassicRoleAssignment;
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Modifier.UAV", "UAV");
    public override Color GroupColor => UAVModifier.UavColor;
    public override uint GroupPriority => 39;

    [ModdedNumberOption("DivaniMods.Options.UAV.Uses", 1f, 3f, 1f, MiraNumberSuffixes.None)]
    public float UavUses { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.UAV.Duration", 10f, 45f, 5f, MiraNumberSuffixes.Seconds)]
    public float UavDuration { get; set; } = 30f;

    [ModdedNumberOption("DivaniMods.Options.UAV.Cooldown", 15f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float UavCooldown { get; set; } = 30f;

    [ModdedToggleOption("DivaniMods.Options.UAV.ShowPlayerColors")]
    public bool ShowPlayerColorsOption { get; set; }

    [ModdedToggleOption("DivaniMods.Options.UAV.NotifyOthers")]
    public bool NotifyOthersOption { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.UAV.FriendliesShareVision")]
    public bool FriendliesShareVisionOption { get; set; } = true;

    public ModdedEnumOption<UAVRevealMode> RevealMode { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.UAV.RevealMode"), UAVRevealMode.Constant);

    [ModdedNumberOption("DivaniMods.Options.UAV.RadarSweepInterval", 0.5f, 5f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float RadarSweepInterval { get; set; } = 1f;

    public bool ShowPlayerColors => ShowPlayerColorsOption;
    public bool NotifyOthers => NotifyOthersOption;
    public bool FriendliesShareVision => FriendliesShareVisionOption;
    public bool Sweeping => RevealMode.Value == UAVRevealMode.Sweeping;
    public float SweepInterval => RadarSweepInterval;
}