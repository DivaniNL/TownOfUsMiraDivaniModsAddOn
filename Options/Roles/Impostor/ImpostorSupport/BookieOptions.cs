using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorSupport;

namespace DivaniMods.Options.Roles.Impostor.ImpostorSupport;

public sealed class BookieOptions : AbstractOptionGroup<BookieRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Bookie", "Bookie");

    [ModdedNumberOption("DivaniMods.Options.Bookie.RollCooldown", 10f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float RollCooldown { get; set; } = 30f;

    [ModdedNumberOption("DivaniMods.Options.Bookie.StartingUses", 0f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float StartingUses { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.Bookie.KillsPerExtraUse", 1f, 3f, 1f, MiraNumberSuffixes.None, "0")]
    public float KillsPerExtraUse { get; set; } = 3f;

    [ModdedNumberOption("DivaniMods.Options.Bookie.MaxSpinsPerRound", 1f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float MaxSpinsPerRound { get; set; } = 2f;

    [ModdedNumberOption("DivaniMods.Options.Bookie.PositiveEffectSlots", 1f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float PositiveEffectSlots { get; set; } = 5f;

    [ModdedNumberOption("DivaniMods.Options.Bookie.NegativeEffectSlots", 1f, 7f, 1f, MiraNumberSuffixes.None, "0")]
    public float NegativeEffectSlots { get; set; } = 7f;

    [ModdedNumberOption("DivaniMods.Options.Bookie.PositiveEffectRounds", 1f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float PositiveEffectRounds { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.Bookie.NegativeEffectRounds", 1f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float NegativeEffectRounds { get; set; } = 1f;

    [ModdedToggleOption("DivaniMods.Options.Bookie.EnableLightHeadedness")]
    public bool EnableLightHeadedness { get; set; } = true;
}
