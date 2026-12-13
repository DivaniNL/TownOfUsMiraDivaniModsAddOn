using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Translation;
using DivaniMods.Roles.Impostor.ImpostorSupport;
using TownOfUs.Modules.Localization;

namespace DivaniMods.Options.Roles.Impostor.ImpostorSupport;

public enum DeadlockLockdownMode
{
    TasksOnly,
    DoorsOnly,
    Both
}

public sealed class DeadlockOptions : AbstractOptionGroup<DeadlockRole>
{
    public override string GroupName => MiraLocaleManager.Get("DivaniMods.Role.Deadlock", "Deadlock");

    [ModdedNumberOption("DivaniMods.Options.Deadlock.LockdownDuration", 5f, 30f, 5f, MiraNumberSuffixes.Seconds)]
    public float LockdownDuration { get; set; } = 10f;

    [ModdedNumberOption("DivaniMods.Options.Deadlock.LockdownCooldown", 20f, 120f, 5f, MiraNumberSuffixes.Seconds)]
    public float LockdownCooldown { get; set; } = 45f;

    [ModdedNumberOption("DivaniMods.Options.Deadlock.InitialCharges", 0f, 5f, 1f, MiraNumberSuffixes.None)]
    public float InitialCharges { get; set; } = 1f;

    [ModdedNumberOption("DivaniMods.Options.Deadlock.ChargesPerKill", 0f, 3f, 1f, MiraNumberSuffixes.None)]
    public float ChargesPerKill { get; set; } = 1f;

    public ModdedEnumOption<DeadlockLockdownMode> LockdownEffects { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Deadlock.LockdownEffects"),
        DeadlockLockdownMode.Both);
}