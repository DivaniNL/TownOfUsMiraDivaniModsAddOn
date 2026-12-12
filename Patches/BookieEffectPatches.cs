using HarmonyLib;
using MiraAPI.Modifiers;
using DivaniMods.Modifiers.Impostor;
using TownOfUs.Utilities;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.CalculateLightRadius))]
public static class BookieVisionPatch
{
    public static void Postfix(NetworkedPlayerInfo player, ref float __result)
    {
        if (player == null)
        {
            return;
        }

        var playerControl = MiscUtils.PlayerById(player.PlayerId);
        if (!playerControl || !playerControl.AmOwner ||
            !playerControl.TryGetModifier<BookieEffectModifier>(out var effect))
        {
            return;
        }

        if (effect.Effect == BookieEffect.Vision)
        {
            __result *= 1.75f;
        }
        else if (effect.Effect == BookieEffect.ReducedVision)
        {
            __result *= 0.65f;
        }
    }
}

[HarmonyPatch(typeof(LogicOptions), nameof(LogicOptions.GetPlayerSpeedMod))]
public static class BookieDrunkControlsPatch
{
    public static void Postfix(PlayerControl pc, ref float __result)
    {
        if (pc && pc.AmOwner &&
            pc.HasModifier<BookieEffectModifier>(effect => effect.Effect == BookieEffect.Drunk))
        {
            __result *= -1f;
        }
    }
}
