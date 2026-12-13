using HarmonyLib;
using DivaniMods.Events.Crewmate.CrewmateKilling;
using DivaniMods.Roles.Crewmate.CrewmateAfterlife;

namespace DivaniMods.Patches;

[HarmonyPatch]
internal static class RetributionistDisconnectPatch
{
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnPlayerLeft))]
    [HarmonyPostfix]
    public static void OnPlayerLeftPostfix()
    {
        RetributionistManager.PurgeDisconnected();
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    [HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
    public static void ResetPostfix()
    {
        RetributionistManager.Reset();
        VengefulSoulRole.ResetActiveCount();
    }
}
