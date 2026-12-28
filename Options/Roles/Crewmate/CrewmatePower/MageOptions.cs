using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Crewmate.CrewmatePower;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Crewmate.CrewmatePower;

public enum EnergizeTiming
{
    AfterDelay,
    AfterMeeting,
}

public enum EnergizeNeutralBenignMode
{
    Nerf,
    Buff,
    None,
}

public enum ShockShieldVisibility
{
    Mage,
    MageAndTarget,
    Teammates,
}

public sealed class MageOptions : AbstractOptionGroup<MageRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Mage", "Mage");

    [ModdedNumberOption("DivaniMods.Options.Mage.SpellCooldown", 10f, 90f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float SpellCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Mage.MaxShockShieldUses", 0, 15, 1, MiraNumberSuffixes.None, "0", true)]
    public float MaxShockShieldUses { get; set; } = 3;

    [ModdedNumberOption("DivaniMods.Options.Mage.MaxEnergizeUses", 0, 15, 1, MiraNumberSuffixes.None, "0", true)]
    public float MaxEnergizeUses { get; set; } = 3;

    [ModdedNumberOption("DivaniMods.Options.Mage.MaxIllusionUses", 0, 15, 1, MiraNumberSuffixes.None, "0", true)]
    public float MaxIllusionUses { get; set; } = 3;

    [ModdedNumberOption("DivaniMods.Options.Mage.ShockShieldDuration", 5f, 30f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float ShockShieldDuration { get; set; } = 12.5f;

    public ModdedEnumOption<ShockShieldVisibility> ShockShieldVisibleTo { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mage.ShockShieldVisibleTo"), ShockShieldVisibility.MageAndTarget,
        allowedValues: null,
        values: ["DivaniMods.Options.Mage.ShockShieldVisibleTo.Mage", "DivaniMods.Options.Mage.ShockShieldVisibleTo.MageAndTarget", "DivaniMods.Options.Mage.ShockShieldVisibleTo.Teammates"]);

    [ModdedToggleOption("DivaniMods.Options.Mage.MageNotifiedOnAttack")]
    public bool MageNotifiedOnAttack { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Mage.ShockShieldReactsToInteractions")]
    public bool ShockShieldReactsToInteractions { get; set; } = true;

    public ModdedEnumOption<EnergizeTiming> EnergizeApplyTiming { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mage.EnergizeApplyTiming"), EnergizeTiming.AfterMeeting,
        allowedValues: null,
        values: ["DivaniMods.Options.Mage.EnergizeApplyTiming.AfterDelay", "DivaniMods.Options.Mage.EnergizeApplyTiming.AfterMeeting"]);

    public ModdedEnumOption<EnergizeNeutralBenignMode> EnergizeNeutralBenign { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Mage.EnergizeNeutralBenign"), EnergizeNeutralBenignMode.Nerf,
        allowedValues: null,
        values: ["DivaniMods.Options.Mage.EnergizeNeutralBenign.Removed", "DivaniMods.Options.Mage.EnergizeNeutralBenign.Added", "DivaniMods.Options.Mage.EnergizeNeutralBenign.Ignored"]);

    [ModdedNumberOption("DivaniMods.Options.Mage.EnergizeDelay", 0f, 15f, 0.5f, MiraNumberSuffixes.Seconds)]
    public float EnergizeDelay { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Mage.IllusionDuration", 5f, 30f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float IllusionDuration { get; set; } = 12.5f;

    [ModdedToggleOption("DivaniMods.Options.Mage.IllusionTargetKnows")]
    public bool IllusionTargetKnows { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Mage.CrewKillingSeesIllusioned")]
    public bool CrewKillingSeesIllusioned { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Mage.NeutralEvilSeesIllusioned")]
    public bool NeutralEvilSeesIllusioned { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Mage.NeutralBenignSeesIllusioned")]
    public bool NeutralBenignSeesIllusioned { get; set; } = true;
}