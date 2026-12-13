using System;
using System.Collections.Generic;
using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using UnityEngine;

namespace DivaniMods.Utilities;

public static class DivaniUpdateManager
{
    private static readonly List<UpdateCallback> _callbacks = new();
    private static bool _initialized;

    private sealed class UpdateCallback
    {
        public Action? Action;
        public float Interval;
        public float LastRun;
        public string? Name;
    }

    public static void Register(string name, Action action, float interval = 0f)
    {
        _callbacks.Add(new UpdateCallback
        {
            Name = name,
            Action = action,
            Interval = interval,
            LastRun = -interval
        });
    }

    public static void Unregister(string name)
    {
        _callbacks.RemoveAll(c => c.Name == name);
    }

    public static void Tick()
    {
        if (!_initialized)
        {
            Initialize();
        }

        if (AmongUsClient.Instance == null || LobbyBehaviour.Instance != null || ShipStatus.Instance == null)
        {
            return;
        }

        var now = Time.time;
        for (int i = 0; i < _callbacks.Count; i++)
        {
            var cb = _callbacks[i];
            if (now - cb.LastRun >= cb.Interval)
            {
                cb.LastRun = now;
                try
                {
                    cb.Action?.Invoke();
                }
                catch (Exception ex)
                {
                    DivaniModsPlugin.Instance?.Log.LogWarning($"DivaniUpdateManager [{cb.Name}]: {ex.Message}");
                }
            }
        }
    }

    private static void Initialize()
    {
        _initialized = true;
    }

    [RegisterEvent]
    private static void OnGameStart(RoundStartEvent @event)
    {
        if (@event.TriggeredByIntro)
        {
            foreach (var cb in _callbacks)
            {
                cb.LastRun = -cb.Interval;
            }
        }
    }

    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    internal static class DivaniUpdateManagerPatch
    {
        [HarmonyPostfix]
        public static void Postfix() => Tick();
    }
}