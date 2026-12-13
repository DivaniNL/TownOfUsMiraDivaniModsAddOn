using HarmonyLib;
using MiraAPI.Modifiers;
using DivaniMods.Modifiers.Impostor;
using TownOfUs.Modifiers.Game.Universal;
using TownOfUs.Modifiers.Other;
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
        if (!playerControl || !playerControl.AmOwner)
        {
            return;
        }

        var effects = playerControl.GetModifiers<BookieEffectModifier>().ToArray();
        var vision = effects.FirstOrDefault(effect => effect.Effect == BookieEffect.Vision);
        if (vision != null)
        {
            __result *= 1f + 0.75f * vision.Stacks;
        }

        var reducedVision = effects.FirstOrDefault(effect => effect.Effect == BookieEffect.ReducedVision);
        if (reducedVision != null)
        {
            __result *= Mathf.Pow(0.65f, reducedVision.Stacks);
        }
    }
}

[HarmonyPatch(typeof(PlayerControl), "IsFlashlightEnabled")]
public static class BookieReducedVisionFlashlightPatch
{
    public static void Postfix(PlayerControl __instance, ref bool __result)
    {
        if (!__instance || !__instance.AmOwner ||
            !__instance.HasModifier<BookieEffectModifier>(effect =>
                effect.Effect == BookieEffect.ReducedVision))
        {
            return;
        }

        __result = true;
    }
}

[HarmonyPatch(typeof(LogicOptions), nameof(LogicOptions.GetPlayerSpeedMod))]
public static class BookieAdhdSpeedPatch
{
    public static void Postfix(PlayerControl pc, ref float __result)
    {
        if (pc && pc.AmOwner &&
            pc.TryGetModifier<BookieEffectModifier>(out var adhd, effect => effect.IsAdhdSpeedActive))
        {
            __result *= 1f + 0.5f * adhd.Stacks;
        }
    }
}

[HarmonyPatch(typeof(PlayerPhysics), nameof(PlayerPhysics.FixedUpdate))]
public static class BookieDrunkPhysicsPatch
{
    public static void Postfix(PlayerPhysics __instance)
    {
        var player = __instance.myPlayer;
        if (!__instance.AmOwner || !player || !GameData.Instance || !player.CanMove || player.Data.IsDead ||
            !player.HasModifier<BookieEffectModifier>(effect => effect.Effect == BookieEffect.Drunk))
        {
            return;
        }

        // Town of Us already inverts in these cases; inverting again would cancel it out.
        if (player.HasModifier<DrunkModifier>() ||
            player.HasModifier<RoleblockedModifier>(mod => mod.InvertControls))
        {
            return;
        }

        __instance.body.velocity *= -1;
    }
}

[HarmonyPatch(typeof(PlayerControl), nameof(PlayerControl.PlayStepSound))]
public static class BookieLightHeadednessStepPatch
{
    public static void Postfix(PlayerControl __instance)
    {
        if (!__instance || !__instance.AmOwner ||
            !__instance.TryGetModifier<BookieEffectModifier>(out var effect, mod =>
                mod.Effect == BookieEffect.LightHeadedness))
        {
            return;
        }

        effect.TriggerLightHeadedShake();
    }
}

[HarmonyPatch(typeof(FollowerCamera), nameof(FollowerCamera.Update))]
public static class BookieLightHeadednessShakePatch
{
    private static FollowerCamera? _shakenCamera;
    private static Vector3 _appliedOffset;

    public static void Prefix(FollowerCamera __instance)
    {
        var mainCamera = Camera.main;
        if (mainCamera == null || mainCamera.GetComponent<FollowerCamera>() != __instance)
        {
            return;
        }

        if (_shakenCamera == __instance && _appliedOffset != Vector3.zero)
        {
            __instance.transform.position -= _appliedOffset;
        }

        _shakenCamera = __instance;
        _appliedOffset = Vector3.zero;
    }

    public static void Postfix(FollowerCamera __instance)
    {
        var mainCamera = Camera.main;
        var player = PlayerControl.LocalPlayer;
        if (mainCamera == null || mainCamera.GetComponent<FollowerCamera>() != __instance ||
            player == null || !player.AmOwner)
        {
            return;
        }

        var lightHeadedness = player.GetModifiers<BookieEffectModifier>()
            .FirstOrDefault(effect => effect.IsLightHeadedShaking);
        if (lightHeadedness == null)
        {
            return;
        }

        var time = Time.unscaledTime;
        _appliedOffset = new Vector3(
            Mathf.Sin(time * 47f) * 0.035f,
            Mathf.Sin(time * 59f) * 0.025f,
            0f) * lightHeadedness.Stacks;
        __instance.transform.position += _appliedOffset;
    }
}
