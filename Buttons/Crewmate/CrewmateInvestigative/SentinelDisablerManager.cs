using AmongUs.GameOptions;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using DivaniMods.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Crewmate.CrewmateInvestigative;

public static class SentinelDisablerManager
{
    private const string DisabledTimerId = "divani.sentinel.disabled";
    private static int _activeBeaconIndex = -1;
    private static float _effectEndTime;
    private static float _cooldownEndTime;
    private static bool _modifierAddPending;
    private static bool _modifierRemovePending;
    private static bool _removeModifierAfterAdd;

    public static bool IsActive => _activeBeaconIndex >= 0 && Time.time < _effectEndTime;
    public static bool IsCoolingDown => Time.time < _cooldownEndTime;
    public static float EffectTimeRemaining => IsActive ? Mathf.Max(0f, _effectEndTime - Time.time) : 0f;
    public static float CooldownProgress
    {
        get
        {
            if (IsActive)
            {
                return 1f;
            }

            var cooldownDuration = OptionGroupSingleton<SentinelOptions>.Instance.DisableRoomCooldown;
            return cooldownDuration > 0f
                ? Mathf.Clamp01((_cooldownEndTime - Time.time) / cooldownDuration)
                : 0f;
        }
    }

    public static bool HasUnlockedBeacon =>
        BeaconManager.Beacons.Any(beacon => beacon.DisableUnlocked);

    public static bool CanOpenMap(PlayerControl? player)
    {
        return player != null && player.Data != null && !player.Data.IsDead
               && player.Data.Role is SentinelRole && HasUnlockedBeacon;
    }

    public static bool CanDisableBeacon(int beaconIndex)
    {
        return CanOpenMap(PlayerControl.LocalPlayer)
               && !IsActive && !IsCoolingDown
               && beaconIndex >= 0 && beaconIndex < BeaconManager.Beacons.Count
               && BeaconManager.Beacons[beaconIndex].DisableUnlocked;
    }

    public static void Update()
    {
        var localPlayer = PlayerControl.LocalPlayer;
        if (!ShipStatus.Instance || localPlayer == null || localPlayer.Data == null
            || localPlayer.Data.IsDead || localPlayer.Data.Disconnected)
        {
            RemoveLocalEffect();
            return;
        }

        if (_activeBeaconIndex >= 0 && Time.time >= _effectEndTime)
        {
            _activeBeaconIndex = -1;
        }

        var shouldBeDisabled = IsActive
                               && _activeBeaconIndex < BeaconManager.Beacons.Count
                               && IsPlayerInsideActiveRoom(localPlayer);
        UpdateLocalModifier(localPlayer, shouldBeDisabled);
        UpdateDisabledTimer(shouldBeDisabled);
    }

    [MethodRpc((uint)DivaniRpcCalls.SentinelDisableRoom)]
    public static void RpcStartRoomDisable(PlayerControl sender, int beaconIndex)
    {
        if (sender == null || sender.Data == null || sender.Data.IsDead
            || sender.Data.Role is not SentinelRole
            || _activeBeaconIndex >= 0 && Time.time < _effectEndTime
            || Time.time < _cooldownEndTime
            || beaconIndex < 0 || beaconIndex >= BeaconManager.Beacons.Count
            || !BeaconManager.Beacons[beaconIndex].DisableUnlocked)
        {
            return;
        }

        var options = OptionGroupSingleton<SentinelOptions>.Instance;
        _activeBeaconIndex = beaconIndex;
        _effectEndTime = Time.time + options.DisableRoomDuration;
        _cooldownEndTime = _effectEndTime + options.DisableRoomCooldown;
    }

    public static void Reset()
    {
        _activeBeaconIndex = -1;
        _effectEndTime = 0f;
        _cooldownEndTime = 0f;
        RemoveLocalEffect();
    }

    private static void RemoveLocalEffect()
    {
        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer != null)
        {
            UpdateLocalModifier(localPlayer, false);
        }
        else
        {
            _modifierAddPending = false;
            _modifierRemovePending = false;
            _removeModifierAfterAdd = false;
        }

        DivaniTimers.Remove(DisabledTimerId);
    }

    private static void UpdateDisabledTimer(bool show)
    {
        if (!show || EffectTimeRemaining <= 0f)
        {
            DivaniTimers.Remove(DisabledTimerId);
            return;
        }

        var title = MiraLocaleManager.Get("DivaniMods.Role.Sentinel.Timer.AbilitiesDisabled");
        var color = ColorUtility.ToHtmlStringRGB(DivaniColors.Sentinel);
        DivaniTimers.Set(
            DisabledTimerId,
            $"<b><color=#{color}>{title}</color></b>",
            DivaniAssets.SentinelIcon.LoadAsset(),
            EffectTimeRemaining,
            useLocalTimeDelta: false);
    }

    private static bool IsPlayerInsideActiveRoom(PlayerControl player)
    {
        var beacon = BeaconManager.Beacons[_activeBeaconIndex];
        var room = BeaconManager.GetShipRoom(beacon.Position);
        return room?.roomArea != null && room.roomArea.OverlapPoint(player.GetTruePosition());
    }

    private static void UpdateLocalModifier(PlayerControl player, bool shouldBeDisabled)
    {
        var hasModifier = player.HasModifier<SentinelDisabledModifier>();

        if (_modifierRemovePending)
        {
            if (hasModifier)
            {
                return;
            }

            _modifierRemovePending = false;
        }

        if (_modifierAddPending)
        {
            if (!hasModifier)
            {
                _removeModifierAfterAdd |= !shouldBeDisabled;
                return;
            }

            _modifierAddPending = false;
            if (_removeModifierAfterAdd || !shouldBeDisabled)
            {
                player.RemoveModifier<SentinelDisabledModifier>();
                _modifierRemovePending = true;
                _removeModifierAfterAdd = false;
                return;
            }
        }

        if (hasModifier)
        {
            if (!shouldBeDisabled)
            {
                player.RemoveModifier<SentinelDisabledModifier>();
                _modifierRemovePending = true;
            }

            return;
        }

        if (shouldBeDisabled)
        {
            _modifierAddPending = player.AddModifier<SentinelDisabledModifier>() != null;
        }
    }
}
