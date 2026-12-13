using System;
using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using DivaniMods.Utilities;
using DivaniMods.Patches;
using DivaniMods.Buttons.Crewmate.CrewmateProtective;
using DivaniMods.Modules;
using DivaniMods.Buttons.Neutral.NeutralKilling;
using DivaniMods.Buttons.Crewmate.CrewmateSupport;
using DivaniMods.Buttons.Crewmate.CrewmateInvestigative;

namespace DivaniMods.Patches;

[HarmonyPatch]
public static class DivaniUpdateRegistration
{
    private static bool _registered;

    [HarmonyPatch(typeof(IntroCutscene), nameof(IntroCutscene.CoBegin))]
    [HarmonyPostfix]
    public static void OnIntroBegin()
    {
        if (!_registered) RegisterAll();
    }

    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Start))]
    [HarmonyPostfix]
    public static void OnShipStart()
    {
        if (!_registered) RegisterAll();
    }

    // Late join: CoStartGame runs when the game starts for a client (including late join)
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.CoStartGame))]
    [HarmonyPostfix]
    public static void OnCoStartGame()
    {
        if (!_registered) RegisterAll();
    }

    private static void RegisterAll()
    {
        _registered = true;

        // Every frame (0 interval) - critical visual updates that must be frame-perfect
        DivaniUpdateManager.Register("UseButtonOverride", UseButtonOverridePatch.ApplyOverride, 0f);
        DivaniUpdateManager.Register("PortalOutlines", PortalManager.UpdatePortalOutlines, 0f);

        // 0.1s (100ms) - Button state updates, timer displays
        DivaniUpdateManager.Register("FragBombButton", FragBombButton.UpdateVisuals, 0.1f);
        DivaniUpdateManager.Register("FragGiveBombButton", FragGiveBombButton.UpdateVisuals, 0.1f);
        DivaniUpdateManager.Register("FragBombState", FragBombState.Tick, 0.1f);
        DivaniUpdateManager.Register("LockdownButtonTimer", LockdownPatch.UpdateLockdownButtonTimer, 0.1f);
        DivaniUpdateManager.Register("BearTrapReportButton", BearTrapPatch.UpdateReportButtonVisibility, 0.1f);
        DivaniUpdateManager.Register("InnocentReportButton", InnocentPatch.UpdateReportButtonGreyout, 0.1f);
        DivaniUpdateManager.Register("MonsterHud", MonsterPatches.UpdateMonsterHud, 0.1f);
        DivaniUpdateManager.Register("RevenantOutline", RevenantOutlinePatch.UpdateOutlines, 0.1f);
        DivaniUpdateManager.Register("RevenantHideVent", RevenantHideVanillaVentButtonPatch.UpdateVentButton, 0.1f);
        DivaniUpdateManager.Register("RevenantHideRoles", RevenantHideRolesPatch.UpdateHiddenRoles, 0.1f);
        DivaniUpdateManager.Register("DomeManager", DomeManager.Tick, 0.1f);
        DivaniUpdateManager.Register("CursedButtons", RetributionistCursePatches.UpdateCursedButtons, 0.1f);

        // 0.25s (250ms) - Player tracking, notifications, heavier operations
        DivaniUpdateManager.Register("SentinelBeacons", SentinelPatch.UpdateBeacons, 0.25f);
        DivaniUpdateManager.Register("SentinelRoomDisable", SentinelDisablerManager.Update, 0f);
        DivaniUpdateManager.Register("MoleVentTimer", MoleVentTimeLimitPatch.UpdateVentTimer, 0.25f);
        DivaniUpdateManager.Register("PlagueDoctorStatus", PlagueDoctorPatch.UpdateStatus, 0.25f);
        DivaniUpdateManager.Register("RoundChatManager", RoundChatManager.UpdateChat, 0.25f);
        DivaniUpdateManager.Register("DutchDoors", DutchMemeSoundpackPatch.PollDoorsPostfix, 0.25f);

        // ~0.13s (8 frames at 60fps) - Visual effects
        DivaniUpdateManager.Register("RainbowCamo", RainbowCamoCommsPatch.UpdateRainbow, 0.13f);
    }
}