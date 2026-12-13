using HarmonyLib;
using DivaniMods.Modules;

namespace DivaniMods.Patches;

[HarmonyPatch]
internal static class DomesmithGameEndCleanup
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    [HarmonyPatch(typeof(LobbyBehaviour), nameof(LobbyBehaviour.Start))]
    public static void Postfix()
    {
        DomeManager.Clear();
    }
}
