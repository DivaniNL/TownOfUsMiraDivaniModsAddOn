using AmongUs.GameOptions;
using HarmonyLib;
using MiraAPI.GameEnd;
using MiraAPI.Modifiers;
using DivaniMods.Buttons.Crewmate.CrewmateSupport;
using DivaniMods.Buttons.Neutral.NeutralKilling;
using DivaniMods.Buttons.Impostor.ImpostorKilling;
using DivaniMods.Buttons.Impostor.ImpostorSupport;
using DivaniMods.Modules.Bookie;
using DivaniMods.Modules.Monster;
using DivaniMods.Modules.Watcher;
using DivaniMods.Networking.Crewmate.CrewmateProtective;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Roles.Crewmate.CrewmatePower;
using DivaniMods.Roles.Crewmate.CrewmateSupport;
using DivaniMods.Roles.Impostor.ImpostorSupport;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Game.Alliance;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Achievements;

[HarmonyPatch]
public static class DivaniAchievementPatches
{
    private static int _timeLordResets;
    private static int _bookieBuffStreak;
    private static int _fragPasses;
    private static bool _decryptorAlertFired;
    private static bool _crewpostorTaskWin;
    private static readonly HashSet<byte> RedLightMovers = [];
    private static readonly Dictionary<byte, float> PortalUseTimes = [];

    internal static void ResetRoundState()
    {
        _timeLordResets = 0;
        _bookieBuffStreak = 0;
        _fragPasses = 0;
        _decryptorAlertFired = false;
        _crewpostorTaskWin = false;
        RedLightMovers.Clear();
        PortalUseTimes.Clear();
    }

    internal static bool TryGetPortalUseTime(byte playerId, out float time)
    {
        return PortalUseTimes.TryGetValue(playerId, out time);
    }

    // Time Out: Time Lord resets cooldowns 3 times in a round (tasks or manual button).
    [HarmonyPatch(typeof(ClockstopperButton), nameof(ClockstopperButton.TriggerAbility))]
    [HarmonyPrefix]
    private static void OnTriggerAbility(PlayerControl player)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null || player != local || local.Data?.Role is not TimeLordRole)
        {
            return;
        }

        _timeLordResets++;
        if (_timeLordResets >= 3)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.TimeOut.Key);
        }
    }

    // Wrong Turn: remember when players use portals, so a death shortly after counts.
    [HarmonyPatch(typeof(PortalManager), nameof(PortalManager.RpcUsePortal))]
    [HarmonyPrefix]
    private static void OnRpcUsePortal(PlayerControl user)
    {
        if (user != null)
        {
            PortalUseTimes[user.PlayerId] = Time.time;
        }
    }

    // Indigestion: the Monster dies while still holding 2+ devoured players.
    [HarmonyPatch(typeof(Roles.Neutral.NeutralKilling.MonsterRole), nameof(Roles.Neutral.NeutralKilling.MonsterRole.OnDeath))]
    [HarmonyPrefix]
    private static void OnMonsterDeath(Roles.Neutral.NeutralKilling.MonsterRole __instance)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null || __instance.Player != local)
        {
            return;
        }

        if (MonsterState.CountHeldBy(local.PlayerId) >= 2)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.Indigestion.Key);
        }
    }

    // Red Means Stop: 3 distinct players move during a Watcher red light.
    [HarmonyPatch(typeof(WatcherLightSystem), nameof(WatcherLightSystem.RegisterMover))]
    [HarmonyPrefix]
    private static void OnRegisterMover(byte playerId)
    {
        if (!WatcherLightSystem.IsRedLightActive)
        {
            RedLightMovers.Clear();
            return;
        }

        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data?.Role is not Roles.Neutral.NeutralKilling.WatcherRole)
        {
            return;
        }

        RedLightMovers.Add(playerId);
        if (RedLightMovers.Count >= 3)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.RedMeansStop.Key);
        }
    }

    // Cracked the Code: the Decryptor's evil alert fired this round.
    [HarmonyPatch(typeof(Roles.Crewmate.CrewmateInvestigative.DecryptorRole), nameof(Roles.Crewmate.CrewmateInvestigative.DecryptorRole.RpcDecryptorAlert))]
    [HarmonyPrefix]
    private static void OnDecryptorAlert()
    {
        _decryptorAlertFired = true;
    }

    // Not Under My Roof: a Domesmith's dome cancelled a kill (local placed the dome).
    [HarmonyPatch(typeof(DomesmithRpc), nameof(DomesmithRpc.RpcDomeBlocked))]
    [HarmonyPrefix]
    private static void OnDomeBlocked(byte ownerId)
    {
        var local = PlayerControl.LocalPlayer;
        if (local != null && local.PlayerId == ownerId)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.NotUnderMyRoof.Key);
        }
    }

    // Wrong Number: the Telecom opens a private chat with an Impostor.
    [HarmonyPatch(typeof(TelecomRole), nameof(TelecomRole.RpcSetTransmission))]
    [HarmonyPrefix]
    private static void OnSetTransmission(PlayerControl telecom, byte targetId)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null || telecom != local || local.Data?.Role is not TelecomRole)
        {
            return;
        }

        var target = PlayerControl.AllPlayerControls.FirstOrDefault(p => p != null && p.PlayerId == targetId);
        if (target != null && target.IsImpostor())
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.WrongNumber.Key);
        }
    }

    // Heart Thief: the Thief steals a lover modifier.
    [HarmonyPatch(typeof(PickpocketButton), nameof(PickpocketButton.RpcStealModifier))]
    [HarmonyPrefix]
    private static void OnStealModifier(PlayerControl thief, byte targetId, uint modifierTypeId)
    {
        if (thief != PlayerControl.LocalPlayer)
        {
            return;
        }

        var target = PlayerControl.AllPlayerControls.FirstOrDefault(p => p != null && p.PlayerId == targetId);
        if (target == null)
        {
            return;
        }

        if (target.TryGetModifier<LoverModifier>(out var lover) && lover.TypeId == modifierTypeId &&
            lover.OtherLover != null)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.HeartThief.Key);
        }
    }

    // Jackpot: 3 positive Bookie wheel effects in a row.
    [HarmonyPatch(typeof(BookieRollButton), "ShowEffectNotification")]
    [HarmonyPrefix]
    private static void OnBookieEffect(BookieEffect effect)
    {
        _bookieBuffStreak = BookieWheelSlots.IsBuff(effect) ? _bookieBuffStreak + 1 : 0;
        if (_bookieBuffStreak >= 3)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.Jackpot.Key);
        }
    }

    // Hot Potato: the Frag bomb changed hands 3 times before exploding.
    [HarmonyPatch(typeof(Patches.FragBombState), nameof(Patches.FragBombState.PassBomb))]
    [HarmonyPrefix]
    private static void OnPassBomb()
    {
        if (!Patches.FragBombState.IsActive)
        {
            _fragPasses = 0;
            return;
        }

        _fragPasses++;
    }

    [HarmonyPatch(typeof(Patches.FragBombState), "TriggerExplosion")]
    [HarmonyPrefix]
    private static void OnTriggerExplosion()
    {
        var passes = _fragPasses;
        _fragPasses = 0;

        if (passes < 3)
        {
            return;
        }

        var local = PlayerControl.LocalPlayer;
        if (local != null && local.Data?.Role is Roles.Neutral.NeutralKilling.FragRole)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.HotPotato.Key);
        }
    }

    // This Is Fine: 3 sabotages active at the same time.
    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.RpcUpdateSystem), typeof(SystemTypes), typeof(byte))]
    [HarmonyPostfix]
    private static void OnRpcUpdateSystem()
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data?.Role is not Roles.Impostor.ImpostorPower.DisruptorRole)
        {
            return;
        }

        var ship = ShipStatus.Instance;
        if (ship == null)
        {
            return;
        }

        var activeCount = 0;
        foreach (var system in new[]
                 {
                     SystemTypes.Comms, SystemTypes.Reactor, SystemTypes.LifeSupp, SystemTypes.Electrical,
                     SystemTypes.Laboratory, SystemTypes.HeliSabotage, SystemTypes.MushroomMixupSabotage
                 })
        {
            if (!ship.Systems.TryGetValue(system, out var systemRuntime) ||
                systemRuntime == null)
            {
                continue;
            }

            var activatable = systemRuntime.TryCast<IActivatable>();
            if (activatable is { IsActive: true })
            {
                activeCount++;
            }
        }

        if (activeCount >= 3)
        {
            DivaniAchievementManager.Unlock(DivaniAchievements.ThisIsFine.Key);
        }
    }

    // Captured when WorkhorseRole.CrewpostorTaskWin is set to true, read at game end.
    [HarmonyPatch(typeof(WorkhorseRole), "set_CrewpostorTaskWin")]
    [HarmonyPrefix]
    private static void OnCrewpostorTaskWinSet(bool value)
    {
        if (value)
        {
            _crewpostorTaskWin = true;
        }
    }

    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.OnGameEnd))]
    [HarmonyAfter("mira.api")]
    private sealed class OnGameEndPatch
    {
        [HarmonyPostfix]
        private static void Postfix(EndGameResult endGameResult)
        {
            if (endGameResult == null)
            {
                return;
            }

            var local = PlayerControl.LocalPlayer;
            if (local == null || local.Data == null)
            {
                return;
            }

            if (EndGameResult.CachedWinners == null)
            {
                return;
            }

            var won = EndGameResult.CachedWinners.ToArray()
                .Any(x => x != null && x.PlayerName == local.Data.PlayerName);
            if (!won)
            {
                return;
            }

            switch (local.Data.Role)
            {
                case Roles.Crewmate.CrewmateInvestigative.DecryptorRole when _decryptorAlertFired:
                    DivaniAchievementManager.Unlock(DivaniAchievements.CrackedTheCode.Key);
                    break;
                case WorkhorseRole when WorkhorseRole.CrewpostorTaskWin || _crewpostorTaskWin:
                    DivaniAchievementManager.Unlock(DivaniAchievements.EmployeeOfTheMonth.Key);
                    break;
                case Roles.Neutral.NeutralBenign.CupidRole cupid when cupid.Finalized &&
                         cupid.GetCurrentCouple().Count == 2:
                    DivaniAchievementManager.Unlock(DivaniAchievements.Cupid.Key);
                    break;
                case Roles.Neutral.NeutralOutlier.DuelistRole duelist when duelist.DuelLosses == 0:
                    DivaniAchievementManager.Unlock(DivaniAchievements.Duelist.Key);
                    break;
                case Roles.Neutral.NeutralEvil.InnocentRole innocent when innocent.TauntedKillerId != null:
                    DivaniAchievementManager.Unlock(DivaniAchievements.WhoMe.Key);
                    break;
                case Roles.Impostor.ImpostorPower.SummonerRole when IsRevenantActive():
                    DivaniAchievementManager.Unlock(DivaniAchievements.Summoner.Key);
                    break;
            }
        }

        private static bool IsRevenantActive()
        {
            return PlayerControl.AllPlayerControls.Any(pc =>
                pc != null && pc.Data?.Role is Roles.Impostor.ImpostorAfterlife.RevenantRole { GhostActive: true });
        }
    }
}
