using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Neutral.NeutralEvil;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Neutral.NeutralEvil;

public sealed class PlagueDoctorOptions : AbstractOptionGroup<PlagueDoctorRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.PlagueDoctor", "Plague Doctor");

    [ModdedNumberOption("DivaniMods.Options.PlagueDoctor.InfectCooldown", 5f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float InfectCooldown { get; set; } = 25f;

    [ModdedNumberOption("DivaniMods.Options.PlagueDoctor.MaxInfections", 1f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float MaxInfections { get; set; } = 2f;

    [ModdedNumberOption("DivaniMods.Options.PlagueDoctor.InfectDistance", 0.4f, 2f, 0.2f, MiraNumberSuffixes.Multiplier)]
    public float InfectDistance { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.PlagueDoctor.InfectDuration", 1f, 30f, 1f, MiraNumberSuffixes.Seconds)]
    public float InfectDuration { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.PlagueDoctor.ImmunityTime", 0f, 30f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float ImmunityTime { get; set; } = 10f;

    [ModdedToggleOption("DivaniMods.Options.PlagueDoctor.CanVent")]
    public bool CanVent { get; set; }

    [ModdedToggleOption("DivaniMods.Options.PlagueDoctor.TurnIntoAmne")]
    public bool TurnIntoAmne { get; set; } = true;

    [ModdedToggleOption("DivaniMods.Options.PlagueDoctor.CanWinDead")]
    public bool CanWinDead { get; set; }

    [ModdedToggleOption("DivaniMods.Options.PlagueDoctor.InfectKiller")]
    public bool InfectKiller { get; set; }

    [ModdedToggleOption("DivaniMods.Options.PlagueDoctor.NotifyPlayersWhenInfectionClose")]
    public bool NotifyPlayersWhenInfectionClose { get; set; } = true;

    public ModdedNumberOption NotifyWhenUninfectedLeft { get; } = new(
        "DivaniMods.Options.PlagueDoctor.NotifyWhenUninfectedLeft", 3f, 1f, 14f, 1f, MiraNumberSuffixes.None, "0")
    {
        Visible = () => OptionGroupSingleton<PlagueDoctorOptions>.Instance.NotifyPlayersWhenInfectionClose
    };

    public ModdedEnumOption<NeutralEvilWinOutcome> WinOutcome { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.PlagueDoctor.WinOutcome"),
        NeutralEvilWinOutcome.EndsGame,
        allowedValues: null,
        values: ["DivaniMods.Options.PlagueDoctor.WinOutcome.EndsGame", "DivaniMods.Options.PlagueDoctor.WinOutcome.KillOnePlayer", "DivaniMods.Options.PlagueDoctor.WinOutcome.Nothing"]);
}