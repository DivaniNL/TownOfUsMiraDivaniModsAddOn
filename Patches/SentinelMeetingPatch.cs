using HarmonyLib;
using MiraAPI.GameOptions;
using DivaniMods.Buttons.Crewmate.CrewmateInvestigative;
using DivaniMods.Options;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
internal static class SentinelMeetingPatch
{
    private static void Postfix()
    {
        var sentinelAlive = false;
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player != null && player.Data != null && !player.Data.IsDead && player.Data.Role is SentinelRole)
            {
                sentinelAlive = true;
                break;
            }
        }

        if (sentinelAlive)
        {
            BeaconManager.UnlockDisablerBeacons();
        }

        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer == null || localPlayer.Data == null || localPlayer.Data.IsDead) return;

        if (localPlayer.Data.Role is not SentinelRole) return;

        if (!OptionGroupSingleton<SentinelOptions>.Instance.ShowChatReport) return;

        BeaconManager.ReportBeaconActivity(localPlayer);
    }
}
