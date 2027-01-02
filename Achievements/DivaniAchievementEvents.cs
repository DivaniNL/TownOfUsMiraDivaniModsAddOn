using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.Events.Vanilla.Usables;
using DivaniMods.Buttons.Crewmate.CrewmateInvestigative;
using DivaniMods.Buttons.Crewmate.CrewmateSupport;
using DivaniMods.Buttons.Impostor.ImpostorKilling;
using DivaniMods.Roles.Crewmate.CrewmateSupport;
using DivaniMods.Roles.Impostor.ImpostorKilling;

namespace DivaniMods.Achievements;

[RegisterEventContainer]
public static class DivaniAchievementEvents
{
    private static readonly HashSet<byte> MoleVentUsers = [];
    private static int DeathNotedKillsThisRound;

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent _)
    {
        MoleVentUsers.Clear();
        DeathNotedKillsThisRound = 0;
        DivaniAchievementPatches.ResetRoundState();
    }

    [RegisterEvent]
    public static void OnEnterVent(EnterVentEvent evt)
    {
        var player = evt.Player;
        var vent = evt.Vent;

        if (player == null || vent == null || !vent.name.StartsWith("MoleVent", StringComparison.Ordinal))
        {
            return;
        }

        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data?.Role is not MoleRole)
        {
            return;
        }

        if (MoleVentUsers.Add(player.PlayerId) && MoleVentUsers.Count >= 3)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.UndergroundRailroad.Key);
        }
    }

    [RegisterEvent]
    public static void OnEjected(EjectionEvent evt)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data?.Role is not Roles.Crewmate.CrewmateInvestigative.SentinelRole)
        {
            return;
        }

        var exiled = evt.ExileController?.initData?.networkedPlayer?.Object;
        if (exiled == null)
        {
            return;
        }

        if (BeaconManager.Beacons.Any(b => b.PlayersInRoom.Contains(exiled.PlayerId)))
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.BreadCrumbs.Key);
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent evt)
    {
        var local = PlayerControl.LocalPlayer;
        if (evt.Source == null || evt.Target == null || evt.Source != local ||
            local.Data?.Role is not DeathnoteRole)
        {
            return;
        }

        if (DeathnoteButton.Instance?.IsNoted(evt.Target.PlayerId) == true)
        {
            DeathNotedKillsThisRound++;
            if (DeathNotedKillsThisRound >= 3)
            {
                DivaniAchievementManager.Unlock(DivaniAchievements.FinalPage.Key);
            }
        }
    }

    [RegisterEvent]
    public static void OnPlayerDeath(PlayerDeathEvent evt)
    {
        var victim = evt.Player;
        if (victim == null)
        {
            return;
        }

        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data?.Role is not PortalmakerRole)
        {
            return;
        }

        if (DivaniAchievementPatches.TryGetPortalUseTime(victim.PlayerId, out var time) &&
            Time.time - time <= 60f)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.WrongTurn.Key);
        }
    }
}
