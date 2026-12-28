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

    [ModdedNumberOption("DivaniMods.Options.Bookie.StartingUses", 0, 5, 1, MiraNumberSuffixes.None, "0")]
    public int StartingUses { get; set; } = 1;

    [ModdedNumberOption("DivaniMods.Options.Bookie.KillsPerExtraUse", 1, 3, 1, MiraNumberSuffixes.None, "0")]
    public int KillsPerExtraUse { get; set; } = 3;

    [ModdedNumberOption("DivaniMods.Options.Bookie.MaxSpinsPerRound", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public int MaxSpinsPerRound { get; set; } = 2;

    [ModdedNumberOption("DivaniMods.Options.Bookie.PositiveEffectSlots", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public int PositiveEffectSlots { get; set; } = 5;

    [ModdedNumberOption("DivaniMods.Options.Bookie.NegativeEffectSlots", 1, 7, 1, MiraNumberSuffixes.None, "0")]
    public int NegativeEffectSlots { get; set; } = 7;

    [ModdedNumberOption("DivaniMods.Options.Bookie.PositiveEffectRounds", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public int PositiveEffectRounds { get; set; } = 1;

    [ModdedNumberOption("DivaniMods.Options.Bookie.NegativeEffectRounds", 1, 5, 1, MiraNumberSuffixes.None, "0")]
    public int NegativeEffectRounds { get; set; } = 1;

    [ModdedToggleOption("DivaniMods.Options.Bookie.EnableLightHeadedness")]
    public bool EnableLightHeadedness { get; set; } = true;
}
