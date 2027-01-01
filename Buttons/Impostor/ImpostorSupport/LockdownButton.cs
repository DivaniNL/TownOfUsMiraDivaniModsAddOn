using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities.Assets;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Impostor.ImpostorSupport;
using DivaniMods.Roles.Impostor.ImpostorSupport;
using System.Collections;
using TownOfUs.Buttons;
using UnityEngine;

namespace DivaniMods.Buttons.Impostor.ImpostorSupport;

public sealed class LockdownButton : TownOfUsButton
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Deadlock.Ability.Lockdown");
    public override float Cooldown => OptionGroupSingleton<DeadlockOptions>.Instance.LockdownCooldown;
    public override float EffectDuration => OptionGroupSingleton<DeadlockOptions>.Instance.LockdownDuration;
    public override int MaxUses => (int)OptionGroupSingleton<DeadlockOptions>.Instance.InitialCharges;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.DeadlockLockdownButton;
    public override ButtonLocation Location { get; set; } = ButtonLocation.BottomRight;
    public override Color TextOutlineColor => DivaniColors.Deadlock;
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;

    public static bool IsLockdownActive { get; private set; }
    public static float LockdownTimeRemaining { get; private set; }
    private static float _activeLockdownDuration;
    public static LockdownButton? Instance { get; private set; }
    private static bool _lockdownClosedDoors;

    public static int ChargesPerKill => (int)OptionGroupSingleton<DeadlockOptions>.Instance.ChargesPerKill;
    private static int LockdownMode => (int)OptionGroupSingleton<DeadlockOptions>.Instance.LockdownEffects.Value;
    public static bool ControlsDoorsAndSabotage =>
        LockdownMode == (int)DeadlockLockdownMode.DoorsOnly || LockdownMode == (int)DeadlockLockdownMode.Both;
    public static bool DisablesTasks =>
        LockdownMode == (int)DeadlockLockdownMode.TasksOnly || LockdownMode == (int)DeadlockLockdownMode.Both;

    public int CurrentCharges => UsesLeft;

    private void ApplyUses(int amount)
    {
        amount = Mathf.Max(0, amount);
        if (Button == null)
        {
            UsesLeft = amount;
            return;
        }

        SetUses(amount);
        Button.usesRemainingText.gameObject.SetActive(true);
        Button.usesRemainingSprite.gameObject.SetActive(true);
    }

    public override bool Enabled(RoleBehaviour? role)
    {
        Instance = this;
        return role is DeadlockRole;
    }

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null || player.Data == null || player.Data.IsDead)
        {
            return false;
        }

        if (MeetingHud.Instance || ExileController.Instance)
        {
            return false;
        }

        if (PlayerTask.PlayerHasTaskOfType<IHudOverrideTask>(player))
        {
            return false;
        }

        if (!EffectActive && LimitedUses && UsesLeft <= 0)
        {
            return false;
        }

        if (!base.CanUse())
        {
            return false;
        }

        if (!EffectActive)
        {
            var ship = ShipStatus.Instance;
            if (ship?.Systems != null &&
                ship.Systems.TryGetValue(SystemTypes.Sabotage, out var sabotageSystem) &&
                sabotageSystem?.TryCast<SabotageSystemType>() is { AnyActive: true })
            {
                return false;
            }
        }

        var activeDuration = _activeLockdownDuration > 0f ? _activeLockdownDuration : EffectDuration;
        return (Timer <= 0f && !EffectActive) ||
               (EffectActive && Timer <= activeDuration - 2f);
    }

    public override bool IsEffectCancellable()
    {
        var activeDuration = _activeLockdownDuration > 0f ? _activeLockdownDuration : EffectDuration;
        return IsLockdownActive && Timer <= activeDuration - 2f;
    }

    public override void ClickHandler()
    {
        if (EffectActive)
        {
            if (!CanUse() || !IsEffectCancellable())
            {
                return;
            }

            var player = PlayerControl.LocalPlayer;
            if (player == null)
            {
                return;
            }

            RpcEndLockdown(player);
            EffectActive = false;
            Timer = Cooldown;
            Button?.SetDisabled();
            return;
        }

        base.ClickHandler();
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return;
        }

        var duration = Mathf.Max(0.1f, OptionGroupSingleton<DeadlockOptions>.Instance.LockdownDuration);
        RpcStartLockdown(player, duration);
    }

    public override void OnEffectEnd()
    {
        if (!IsLockdownActive || LockdownTimeRemaining > 0.05f)
        {
            return;
        }

        var player = PlayerControl.LocalPlayer;
        if (player != null && player.AmOwner)
        {
            RpcEndLockdown(player);
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.StartLockdown)]
    private static void RpcStartLockdown(PlayerControl sender, float duration)
    {
        if (sender == null)
        {
            return;
        }

        if (IsLockdownActive)
        {
            return;
        }

        var resolvedDuration = Mathf.Max(0.1f, duration > 0f
            ? duration
            : OptionGroupSingleton<DeadlockOptions>.Instance.LockdownDuration);

        IsLockdownActive = true;
        _activeLockdownDuration = resolvedDuration;
        LockdownTimeRemaining = resolvedDuration;
        if (sender.AmOwner && Instance != null)
        {
            Instance.EffectActive = true;
            Instance.Timer = resolvedDuration;
        }
        Instance?.OverrideName(MiraLocaleManager.Get("DivaniMods.Role.Deadlock.Button.Unlock"));

        if (ControlsDoorsAndSabotage)
        {
            _lockdownClosedDoors = true;
            SetDoorsLocked(true);
        }

        if (DisablesTasks)
        {
            KickPlayersFromTasks();
        }

        Coroutines.Start(LockdownTimerCoroutine(LockdownTimeRemaining));

        if (sender.AmOwner)
        {
            var colorHex = ColorUtility.ToHtmlStringRGB(DivaniColors.Deadlock);
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                $"<b><color=#{colorHex}>{MiraLocaleManager.Get(ControlsDoorsAndSabotage ? "DivaniMods.Role.Deadlock.Notification.LockdownStarted" : "DivaniMods.Role.Deadlock.Notification.TaskLockdownStarted")}</color></b>",
                Color.white,
                new Vector3(0f, 1f, -20f),
                spr: DivaniAssets.DeadlockIcon.LoadAsset());
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.EndLockdown)]
    private static void RpcEndLockdown(PlayerControl sender)
    {
        if (sender == null)
        {
            return;
        }

        var wasActive = IsLockdownActive;
        IsLockdownActive = false;
        _activeLockdownDuration = 0f;
        LockdownTimeRemaining = 0f;
        Instance?.OverrideName(MiraLocaleManager.Get("DivaniMods.Role.Deadlock.Ability.Lockdown"));
        if (_lockdownClosedDoors)
        {
            SetDoorsLocked(false);
            RestartDecontaminationDoorTimers();
            _lockdownClosedDoors = false;
        }

        if (wasActive && sender.AmOwner)
        {
            var colorHex = ColorUtility.ToHtmlStringRGB(DivaniColors.Deadlock);
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                $"<b><color=#{colorHex}>{MiraLocaleManager.Get(ControlsDoorsAndSabotage ? "DivaniMods.Role.Deadlock.Notification.LockdownEnded" : "DivaniMods.Role.Deadlock.Notification.TaskLockdownEnded")}</color></b>",
                Color.white,
                new Vector3(0f, 1f, -20f),
                spr: DivaniAssets.DeadlockIcon.LoadAsset());
        }
    }

    private static IEnumerator LockdownTimerCoroutine(float duration)
    {
        LockdownTimeRemaining = duration;
        var doorRefreshTimer = 0f;

        while (IsLockdownActive && LockdownTimeRemaining > 0f)
        {
            if (LobbyBehaviour.Instance != null || ShipStatus.Instance == null || AmongUsClient.Instance == null)
            {
                ResetLockdown();
                yield break;
            }

            if (!MeetingHud.Instance && !ExileController.Instance &&
                !TownOfUs.Modules.TimeLordRewindSystem.IsRewinding)
            {
                LockdownTimeRemaining -= Time.deltaTime;
                doorRefreshTimer += Time.deltaTime;
                if (_lockdownClosedDoors && doorRefreshTimer >= 1f)
                {
                    SetDoorsLocked(true);
                    doorRefreshTimer = 0f;
                }
            }

            yield return null;
        }

        if (!IsLockdownActive)
        {
            yield break;
        }

        if (LobbyBehaviour.Instance != null || ShipStatus.Instance == null || AmongUsClient.Instance == null)
        {
            ResetLockdown();
            yield break;
        }

        var localPlayer = PlayerControl.LocalPlayer;
        var isDeadlock = localPlayer != null && localPlayer.Data?.Role is DeadlockRole;
        var isHostFallback = !isDeadlock && AmongUsClient.Instance.AmHost && localPlayer != null && !HasConnectedDeadlock();

        if (isDeadlock || isHostFallback)
        {
            RpcEndLockdown(localPlayer!);
        }
        else
        {
            IsLockdownActive = false;
            LockdownTimeRemaining = 0f;
            Instance?.OverrideName(MiraLocaleManager.Get("DivaniMods.Role.Deadlock.Ability.Lockdown"));
            if (_lockdownClosedDoors)
            {
                SetDoorsLocked(false);
                RestartDecontaminationDoorTimers();
                _lockdownClosedDoors = false;
            }
        }

        if (Instance != null)
        {
            Instance.Timer = Instance.Cooldown;
            Instance.EffectActive = false;
        }
    }

    private static bool HasConnectedDeadlock()
    {
        var client = AmongUsClient.Instance;
        if (client == null) return false;

        foreach (var p in PlayerControl.AllPlayerControls)
        {
            if (p != null && p.Data?.Role is DeadlockRole && client.GetClient(p.OwnerId) != null)
            {
                return true;
            }
        }

        return false;
    }

    private static void SetDoorsLocked(bool locked)
    {
        var ship = ShipStatus.Instance;
        if (ship == null || GameOptionsManager.Instance == null ||
            (MapNames)GameOptionsManager.Instance.currentNormalGameOptions.MapId == MapNames.MiraHQ)
        {
            return;
        }

        foreach (var door in ship.AllDoors)
        {
            if (door != null && door.IsOpen == locked)
            {
                door.SetDoorway(!locked);
            }
        }
    }

    private static void RestartDecontaminationDoorTimers()
    {
        var ship = ShipStatus.Instance;
        if (ship?.Systems == null)
        {
            return;
        }

        foreach (var system in ship.Systems.Values)
        {
            var decon = system.TryCast<DeconSystem>();
            if (decon == null)
            {
                continue;
            }

            RestartTimerIfOpen(decon.UpperDoor);
            RestartTimerIfOpen(decon.LowerDoor);
        }
    }

    private static void RestartTimerIfOpen(SomeKindaDoor? door)
    {
        if (door is AutoCloseDoor autoCloseDoor && autoCloseDoor.IsOpen)
        {
            autoCloseDoor.SetDoorway(true);
        }
    }

    private static void KickPlayersFromTasks()
    {
        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer == null || localPlayer.Data?.Role.IsImpostor == true)
        {
            return;
        }

        Minigame.Instance?.Close();
    }

    public static void ResetLockdown()
    {
        if (_lockdownClosedDoors)
        {
            SetDoorsLocked(false);
            RestartDecontaminationDoorTimers();
            _lockdownClosedDoors = false;
        }

        IsLockdownActive = false;
        _activeLockdownDuration = 0f;
        LockdownTimeRemaining = 0f;
        Instance?.OverrideName(MiraLocaleManager.Get("DivaniMods.Role.Deadlock.Ability.Lockdown"));
        if (Instance != null)
        {
            Instance.EffectActive = false;
            Instance.Timer = Instance.Cooldown;
        }
        Instance?.ResetCharges();
    }

    public void AddCharges(int amount)
    {
        if (amount == 0)
        {
            return;
        }

        var cap = MaxUses > 0 ? MaxUses : int.MaxValue;
        ApplyUses((int)Math.Clamp((long)UsesLeft + amount, 0L, cap));
    }

    public void ResetCharges()
    {
        ApplyUses(MaxUses);
    }
}