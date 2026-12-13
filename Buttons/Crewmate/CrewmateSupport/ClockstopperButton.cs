using System;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Events.Crewmate.CrewmateSupport;
using DivaniMods.Networking.Crewmate.CrewmateSupport;
using DivaniMods.Options;
using DivaniMods.Options.Roles.Crewmate.CrewmateSupport;
using TownOfUs.Buttons;
using TownOfUs.Buttons.Crewmate;
using TownOfUs.Modules;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using UnityEngine;

namespace DivaniMods.Buttons.Crewmate.CrewmateSupport;

public sealed class ClockstopperButton : TownOfUsButton
{
    public static ClockstopperButton? Instance { get; private set; }

    private static int _charges;
    private static int _lastKnownTaskCount;

    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.ClockstopperAbility.Button", "Reset");
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override Color TextOutlineColor => TownOfUsColors.TimeLord;
    public override float Cooldown =>
        Math.Clamp(OptionGroupSingleton<TimeLordOptions>.Instance.RewindCooldown + TownOfUsButton.MapCooldown, 5f, 120f);
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.ResetButton;
    public override int MaxUses => Options.MaxCharges == 0 ? -1 : (int)Options.MaxCharges;
    public override ButtonLocation Location { get; set; } = ButtonLocation.BottomRight;

    private static ClockstopperAbilityOptions Options => OptionGroupSingleton<ClockstopperAbilityOptions>.Instance;
    private static ClockstopperTriggerMode TriggerMode => Options.TriggerMode.Value;
    private static bool IsUnlimited => Options.MaxCharges == 0;

    public override bool Enabled(RoleBehaviour? role)
    {
        if (Instance != this)
        {
            Instance = this;
            SetUses(_charges);
        }

        var isTimeLord = role is TimeLordRole && Options.Enabled;
        if (!isTimeLord) return false;

        // Show button only for AbilityButton mode
        return TriggerMode == ClockstopperTriggerMode.AbilityButton;
    }

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        base.FixedUpdate(playerControl);
        if (!playerControl.AmOwner || playerControl.Data?.Role is not TimeLordRole)
        {
            return;
        }

        CheckTaskTrigger(playerControl);
    }

    private static void CheckTaskTrigger(PlayerControl player)
    {
        if (TriggerMode != ClockstopperTriggerMode.TasksCompleted)
            return;

        var taskCount = GetCompletedTaskCount(player);
        var tasksPerTrigger = (int)Options.TasksPerTrigger;
        if (tasksPerTrigger <= 0) return;

        var completedTriggers = taskCount / tasksPerTrigger;
        var previousTriggers = _lastKnownTaskCount / tasksPerTrigger;

        if (completedTriggers > previousTriggers)
        {
            TriggerAbility(player);
        }

        _lastKnownTaskCount = taskCount;
    }

    private static int GetCompletedTaskCount(PlayerControl player)
    {
        if (player?.Data?.Tasks == null) return 0;
        int count = 0;
        for (int i = 0; i < player.Data.Tasks.Count; i++)
        {
            if (player.Data.Tasks[i].Complete) count++;
        }
        return count;
    }

    public override bool CanUse()
    {
        return base.CanUse() && (IsUnlimited || _charges > 0);
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        if (player?.Data?.Role is not TimeLordRole || (!IsUnlimited && _charges <= 0))
        {
            return;
        }

        if (!IsUnlimited)
        {
            _charges--;
            SetUses(_charges);
        }

        TriggerAbility(player);
    }

    public static void TriggerAbility(PlayerControl player)
    {
        ClockstopperRpc.RpcResetCooldowns(player);
        CustomButtonSingleton<TimeLordRewindButton>.Instance?.ResetCooldownAndOrEffect();
    }

    public static void ResetCharges()
    {
        var maxCharges = (int)Options.MaxCharges;
        _charges = maxCharges == 0 ? 0 : Math.Clamp((int)Options.StartingCharges, 0, maxCharges);
        _lastKnownTaskCount = GetLocalCompletedTaskCount();
        Instance?.SetUses(_charges);
    }

    private static int GetLocalCompletedTaskCount()
    {
        var local = PlayerControl.LocalPlayer;
        return local != null ? GetCompletedTaskCount(local) : 0;
    }

    public static void GrantTaskProgress()
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null) return;

        CheckTaskTrigger(local);
    }
}
