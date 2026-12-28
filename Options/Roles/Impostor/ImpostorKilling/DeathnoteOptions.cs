using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Impostor.ImpostorKilling;

public sealed class DeathnoteOptions : AbstractOptionGroup<DeathnoteRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Deathnote", "Deathnote");

    [ModdedNumberOption("DivaniMods.Options.Deathnote.NoteCooldown", 5f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float NoteCooldown { get; set; } = 15f;

    [ModdedNumberOption("DivaniMods.Options.Deathnote.NoteDuration", 0f, 120f, 5f, "0", "Permanent", MiraNumberSuffixes.Seconds)]
    public float NoteDuration { get; set; }

    [ModdedNumberOption("DivaniMods.Options.Deathnote.MaxNotes", 1, 10, 1, MiraNumberSuffixes.None, "0")]
    public float MaxNotes { get; set; } = 3;

    [ModdedToggleOption("DivaniMods.Options.Deathnote.NotesRevealedOnDeath")]
    public bool NotesRevealedOnDeath { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Deathnote.SuicideTriggersNotes")]
    public bool SuicideTriggersNotes { get; set; }
}