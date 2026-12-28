using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralBenign;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Neutral.NeutralBenign;

public enum CupidProtectShowOptions
{
    Cupid,
    CupidAndLovers,
    Everyone
}

public enum CupidBecomeOptions
{
    Crew,
    Amnesiac,
    Survivor,
    Mercenary,
    Jester,
    CupidDies
}

public sealed class CupidOptions : AbstractOptionGroup<CupidRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Cupid", "Cupid");

    [ModdedNumberOption("DivaniMods.Options.Cupid.MatchmakeCooldown", 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float MatchmakeCooldown { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Cupid.ProtectCooldown", 5f, 120f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float ProtectCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.Cupid.ProtectDuration", 5f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float ProtectDuration { get; set; } = 10f;

    public ModdedEnumOption<CupidProtectShowOptions> ShowProtect { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Cupid.ShowProtect"), CupidProtectShowOptions.CupidAndLovers,
        allowedValues: null,
        values: ["DivaniMods.Options.Cupid.ShowProtect.Cupid", "DivaniMods.Options.Cupid.ShowProtect.CupidAndLovers", "DivaniMods.Options.Cupid.ShowProtect.Everyone"]);

    public ModdedEnumOption<CupidBecomeOptions> OnLoverDeath { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Cupid.OnLoverDeath"), CupidBecomeOptions.Amnesiac,
        allowedValues: null,
        values: ["DivaniMods.Options.Cupid.OnLoverDeath.Crew", "DivaniMods.Options.Cupid.OnLoverDeath.Amnesiac", "DivaniMods.Options.Cupid.OnLoverDeath.Survivor", "DivaniMods.Options.Cupid.OnLoverDeath.Mercenary", "DivaniMods.Options.Cupid.OnLoverDeath.Jester", "DivaniMods.Options.Cupid.OnLoverDeath.CupidDies"]);

    [ModdedToggleOption("DivaniMods.Options.Cupid.CupidRevivedOnLoversRevive")]
    public bool CupidRevivedOnLoversRevive { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Cupid.LoversKnowCupid")]
    public bool LoversKnowCupid { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Cupid.CupidKnowsLoverRoles")]
    public bool CupidKnowsLoverRoles { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Cupid.ProtectSeparately")]
    public bool ProtectSeparately { get; set; }
}