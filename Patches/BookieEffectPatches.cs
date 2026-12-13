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
        if (!playerControl || !playerControl.AmOwner)
        {
            return;
        }

        var effects = playerControl.GetModifiers<BookieEffectModifier>().ToArray();
        if (effects.Any(effect => effect.Effect == BookieEffect.Vision))
        {
            __result *= 1.75f;
        }
        if (effects.Any(effect => effect.Effect == BookieEffect.ReducedVision))
        {
            __result *= 0.65f;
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

[HarmonyPatch(typeof(PlayerPhysics), "FixedUpdate")]
public static class BookieDrunkControlsPatch
{
    private static readonly System.Reflection.FieldInfo? BodyField =
        AccessTools.Field(typeof(PlayerPhysics), "body");

    public static void Postfix(PlayerPhysics __instance)
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null || !player.AmOwner || player.MyPhysics != __instance ||
            !player.CanMove || player.Data == null || player.Data.IsDead ||
            !player.HasModifier<BookieEffectModifier>(effect => effect.Effect == BookieEffect.Drunk))
        {
            return;
        }

        if (BodyField?.GetValue(__instance) is Rigidbody2D body)
        {
            body.velocity *= -1f;
        }
    }
}

[HarmonyPatch(typeof(LogicOptions), nameof(LogicOptions.GetPlayerSpeedMod))]
public static class BookieAdhdSpeedPatch
{
    public static void Postfix(PlayerControl pc, ref float __result)
    {
        if (pc && pc.AmOwner &&
            pc.HasModifier<BookieEffectModifier>(effect => effect.IsAdhdSpeedActive))
        {
            __result *= 1.5f;
        }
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
            0f);
        __instance.transform.position += _appliedOffset;
    }
}
