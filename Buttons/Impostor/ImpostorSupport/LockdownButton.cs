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
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;

    public static bool IsLockdownActive { get; private set; }
    public static float LockdownTimeRemaining { get; private set; }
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
        if (Button == null)
        {
            UsesLeft = Mathf.Max(0, amount);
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

        return base.CanUse();
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return;
        }

        if (LimitedUses)
        {
            UsesLeft--;
            Button?.SetUsesRemaining(UsesLeft);
        }

        if (HasEffect)
        {
            EffectActive = true;
            Timer = EffectDuration;
        }

        RpcStartLockdown(player);
    }

    public override void OnEffectEnd()
    {
        if (!EffectActive)
        {
            return;
        }

        EffectActive = false;
        var player = PlayerControl.LocalPlayer;
        if (player != null && player.AmOwner)
        {
            RpcEndLockdown(player);
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.StartLockdown)]
    private static void RpcStartLockdown(PlayerControl sender)
    {
        if (sender == null)
        {
            return;
        }

        IsLockdownActive = true;
        LockdownTimeRemaining = OptionGroupSingleton<DeadlockOptions>.Instance.LockdownDuration;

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
            var colorHex = ColorUtility.ToHtmlStringRGB(TownOfUsColors.Impostor);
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

        IsLockdownActive = false;
        LockdownTimeRemaining = 0f;
        if (_lockdownClosedDoors)
        {
            SetDoorsLocked(false);
            RestartDecontaminationDoorTimers();
            _lockdownClosedDoors = false;
        }

        if (sender.AmOwner)
        {
            var colorHex = ColorUtility.ToHtmlStringRGB(TownOfUsColors.Impostor);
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

        if (IsLockdownActive)
        {
            var localPlayer = PlayerControl.LocalPlayer;
            if (localPlayer != null && localPlayer.AmOwner)
            {
                RpcEndLockdown(localPlayer);
            }
            else
            {
                IsLockdownActive = false;
                LockdownTimeRemaining = 0f;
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
        LockdownTimeRemaining = 0f;
        Instance?.ResetCharges();
    }

    public void AddCharges(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        var cap = MaxUses > 0 ? MaxUses : int.MaxValue;
        ApplyUses(Mathf.Min(cap, UsesLeft + amount));
    }

    public void ResetCharges()
    {
        ApplyUses(MaxUses);
    }
}