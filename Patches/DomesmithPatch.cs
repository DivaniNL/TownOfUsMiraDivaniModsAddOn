using HarmonyLib;
using DivaniMods.Modules;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
internal static class DomesmithGameEndCleanup
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        DomeManager.Clear();
    }
}
