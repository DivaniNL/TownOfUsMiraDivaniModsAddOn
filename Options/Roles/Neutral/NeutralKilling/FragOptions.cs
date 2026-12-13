using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Neutral.NeutralKilling;

public enum FragRewindBehavior
{
    Pause,
    Rewind
}

public sealed class FragOptions : AbstractOptionGroup<FragRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Frag", "Frag");

    [ModdedNumberOption("DivaniMods.Options.Frag.BombTimer", 10f, 45f, 5f, MiraNumberSuffixes.Seconds)]
    public float BombTimer { get; set; } = 20f;

    [ModdedNumberOption("DivaniMods.Options.Frag.GiveBombCooldown", 10f, 60f, 5f, MiraNumberSuffixes.Seconds)]
    public float GiveBombCooldown { get; set; } = 25f;

    [ModdedToggleOption("DivaniMods.Options.Frag.CanVent")]
    public bool CanVent { get; set; }

    [ModdedToggleOption("DivaniMods.Options.Frag.ClericCanDefuse")]
    public bool ClericCanDefuse { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.Frag.NegatesVeteranAlert")]
    public bool NegatesVeteranAlert { get; set; } = true;

    public ModdedEnumOption<FragRewindBehavior> OnTimelordRewind { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Frag.OnTimelordRewind"), FragRewindBehavior.Pause);
}