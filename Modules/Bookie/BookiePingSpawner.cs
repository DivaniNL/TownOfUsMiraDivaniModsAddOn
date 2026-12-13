using AmongUs.GameOptions;
using HarmonyLib;
using UnityEngine;

namespace DivaniMods.Modules.Bookie;

public static class BookiePingSpawner
{
    private static readonly System.Reflection.FieldInfo? DeathArrowPrefabField =
        AccessTools.Field(typeof(NoisemakerRole), "deathArrowPrefab");

    public static NoisemakerArrow CreateAt(Vector3 position, Vector2 target, float duration)
    {
        var roleManager = DestroyableSingleton<RoleManager>.Instance;
        var noisemakerRole = roleManager != null
            ? roleManager.GetRole(RoleTypes.Noisemaker) as NoisemakerRole
            : null;
        if (noisemakerRole == null ||
            DeathArrowPrefabField?.GetValue(noisemakerRole) is not GameObject prefab)
        {
            throw new InvalidOperationException("The vanilla Noisemaker arrow prefab is unavailable.");
        }

        var arrowObject = UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity);
        var arrow = arrowObject != null ? arrowObject.GetComponent<NoisemakerArrow>() : null;
        if (arrow == null)
        {
            if (arrowObject != null)
            {
                UnityEngine.Object.Destroy(arrowObject);
            }

            throw new InvalidOperationException("The vanilla Noisemaker prefab has no arrow component.");
        }

        arrow.SetDuration(duration);
        arrow.alwaysMaxSize = true;
        arrow.target = target;
        arrow.gameObject.SetActive(true);
        return arrow;
    }

    public static void Reclaim(NoisemakerArrow arrow)
    {
        if (arrow != null)
        {
            UnityEngine.Object.Destroy(arrow.gameObject);
        }
    }
}
