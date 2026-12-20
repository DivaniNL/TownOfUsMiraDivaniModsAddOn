using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using DivaniMods.Assets;
using DivaniMods.Buttons.Crewmate.CrewmateInvestigative;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DivaniMods.Patches;

[HarmonyPatch]
public static class SentinelMapPatch
{
    private static readonly Dictionary<BeaconManager.BeaconData, GameObject> Pins = new();
    private static readonly List<BeaconManager.BeaconData> StalePins = new();
    private static MapBehaviour? _map;

    [HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.FixedUpdate))]
    [HarmonyPostfix]
    public static void MapFixedUpdatePostfix(MapBehaviour __instance)
    {
        var localPlayer = PlayerControl.LocalPlayer;
        if (__instance == null || !__instance.isActiveAndEnabled
            || !SentinelDisablerManager.CanOpenMap(localPlayer)
            || localPlayer?.Data?.Role is not SentinelRole
            || MeetingHud.Instance)
        {
            ClearPins();
            return;
        }

        var parent = __instance.HerePoint?.transform.parent;
        if (parent == null)
        {
            ClearPins();
            return;
        }

        if (_map != __instance)
        {
            ClearPins();
            _map = __instance;
        }

        var beacons = BeaconManager.Beacons;
        StalePins.Clear();
        foreach (var beacon in Pins.Keys)
        {
            if (!beacon.DisableUnlocked || !beacons.Contains(beacon))
            {
                StalePins.Add(beacon);
            }
        }

        foreach (var beacon in StalePins)
        {
            DestroyPin(Pins[beacon]);
            Pins.Remove(beacon);
        }

        for (var index = 0; index < beacons.Count; index++)
        {
            var beacon = beacons[index];
            if (!beacon.DisableUnlocked)
            {
                continue;
            }

            if (!Pins.TryGetValue(beacon, out var pin) || pin == null)
            {
                pin = CreatePin(__instance, beacon, index);
                Pins[beacon] = pin;
            }

            var scale = ShipStatus.Instance.MapScale;
            var signX = Mathf.Sign(ShipStatus.Instance.transform.localScale.x);
            pin.transform.localPosition = new Vector3(
                beacon.Position.x / scale * signX,
                beacon.Position.y / scale,
                -2.05f);

            var button = pin.GetComponent<PassiveButton>();
            var renderer = pin.GetComponent<SpriteRenderer>();
            var canActivate = SentinelDisablerManager.CanDisableBeacon(index);
            if (button != null)
            {
                button.enabled = canActivate;
            }

            if (renderer != null)
            {
                renderer.color = DivaniColors.Sentinel;
                renderer.material.SetFloat("_Percent", SentinelDisablerManager.CooldownProgress);
            }
        }
    }

    [HarmonyPatch(typeof(MapBehaviour), nameof(MapBehaviour.Close))]
    [HarmonyPostfix]
    public static void MapClosePostfix()
    {
        ClearPins();
    }

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    [HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
    [HarmonyPostfix]
    public static void ResetOnGameEndOrLobby()
    {
        ClearPins();
    }

    private static GameObject CreatePin(MapBehaviour map, BeaconManager.BeaconData beacon, int index)
    {
        var parent = map.HerePoint.transform.parent;
        var pin = new GameObject($"SentinelMapBeacon{index + 1}");
        pin.transform.SetParent(parent, false);
        pin.layer = map.HerePoint.gameObject.layer;
        pin.transform.localScale = new Vector3(0.25f, 0.25f, 1f);

        var renderer = pin.AddComponent<SpriteRenderer>();
        renderer.sprite = DivaniAssets.SentinelDisableMapIcon.LoadAsset();
        renderer.color = DivaniColors.Sentinel;
        renderer.sortingLayerID = map.HerePoint.sortingLayerID;
        renderer.sortingOrder = map.HerePoint.sortingOrder + 2;

        var sabotageRenderer = HudManager.Instance.SabotageButton.GetComponentInChildren<SpriteRenderer>();
        if (sabotageRenderer == null || sabotageRenderer.sharedMaterial == null)
        {
            throw new InvalidOperationException("Could not find the sabotage button material for Sentinel map cooldown icons.");
        }

        renderer.material = new Material(sabotageRenderer.sharedMaterial);
        renderer.SetCooldownNormalizedUvs();

        var collider = pin.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.8f;

        var button = pin.AddComponent<PassiveButton>();
        button.OnClick = new Button.ButtonClickedEvent();
        button.OnClick.AddListener((Action)(() => SelectBeacon(beacon)));
        button.OnMouseOver = new UnityEvent();
        button.OnMouseOut = new UnityEvent();
        button.Colliders = (Il2CppReferenceArray<Collider2D>)new Collider2D[] { collider };

        return pin;
    }

    private static void SelectBeacon(BeaconManager.BeaconData beacon)
    {
        var index = BeaconManager.Beacons.IndexOf(beacon);
        if (!SentinelDisablerManager.CanDisableBeacon(index))
        {
            return;
        }

        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer == null)
        {
            return;
        }

        SentinelDisablerManager.RpcStartRoomDisable(localPlayer, index);
        MapBehaviour.Instance?.Close();
    }

    private static void ClearPins()
    {
        foreach (var pin in Pins.Values)
        {
            if (pin != null)
            {
                DestroyPin(pin);
            }
        }

        Pins.Clear();
        StalePins.Clear();
        _map = null;
    }

    private static void DestroyPin(GameObject pin)
    {
        var renderer = pin.GetComponent<SpriteRenderer>();
        if (renderer != null && renderer.sharedMaterial != null)
        {
            UnityEngine.Object.Destroy(renderer.material);
        }

        UnityEngine.Object.Destroy(pin);
    }
}
