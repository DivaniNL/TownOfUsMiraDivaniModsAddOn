using PowerTools;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Modules.Bookie;

/// <summary>
/// Creates Hide and Seek style pings (PingBehaviour) that point at a fixed last known location.
/// </summary>
public static class BookiePingSpawner
{
    public static PingBehaviour CreateAt(Transform parent, Vector3 lastKnownPosition)
    {
        var ping = MiscUtils.CreatePing(parent, DivaniColors.Bookie);
        ping.target = lastKnownPosition;
        ping.Update();
        return ping;
    }

    public static void KeepPulsing(PingBehaviour ping)
    {
        var animation = ping.GetComponent<SpriteAnim>();
        if (animation && !animation.IsPlaying())
        {
            animation.Play();
        }
    }

    public static void Reclaim(PingBehaviour ping)
    {
        if (ping != null)
        {
            UnityEngine.Object.Destroy(ping.gameObject);
        }
    }
}
