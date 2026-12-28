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

    [ModdedNumberOption("DivaniMods.Options.Deadlock.InitialCharges", 0, 5, 1, MiraNumberSuffixes.None, "0")]
    public int InitialCharges { get; set; } = 1;

    [ModdedNumberOption("DivaniMods.Options.Deadlock.ChargesPerKill", 0, 3, 1, MiraNumberSuffixes.None, "0")]
    public int ChargesPerKill { get; set; } = 1;

    public ModdedEnumOption<DeadlockLockdownMode> LockdownEffects { get; set; } = new(
        MiraLocaleManager.Get("DivaniMods.Options.Deadlock.LockdownEffects"),
        DeadlockLockdownMode.Both,
        allowedValues: null,
        values: ["DivaniMods.Options.Deadlock.LockdownEffects.TasksOnly", "DivaniMods.Options.Deadlock.LockdownEffects.DoorsOnly", "DivaniMods.Options.Deadlock.LockdownEffects.Both"]);
}