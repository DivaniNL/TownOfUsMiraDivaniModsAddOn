using DivaniMods.Roles.Neutral.NeutralEvil;
using HarmonyLib;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Meeting.Voting;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using MiraAPI.Voting;
using Reactor.Networking.Attributes;
using TownOfUs;
using TownOfUs.Assets;
using TownOfUs.Events.Misc;
using TownOfUs.Modules.Localization;
using TownOfUs.Patches;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;
using DivaniMods.Options;
using UnityEngine;

namespace DivaniMods.Patches;

[HarmonyPatch]
[RegisterEventContainer]
public static class OpportunistPatch
{
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.CoStartGame))]
    [HarmonyPrefix]
    public static void ResetOnGameStart()
    {
        OpportunistRole.ClearAndReload();
    }

    private static bool TryGetOpportunist(byte playerId, out OpportunistRole opp)
    {
        if (OpportunistRole.ActiveOpportunists.TryGetValue(playerId, out opp!) && opp != null)
        {
            return true;
        }

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player != null && player.PlayerId == playerId && player.Data?.Role is OpportunistRole activeOpp)
            {
                OpportunistRole.ActiveOpportunists[playerId] = activeOpp;
                opp = activeOpp;
                return true;
            }
        }

        opp = null!;
        return false;
    }

    private static void EnsureActiveOpportunistsLoaded()
    {
        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player != null && player.Data?.Role is OpportunistRole activeOpp)
            {
                OpportunistRole.ActiveOpportunists[player.PlayerId] = activeOpp;
            }
        }
    }

    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Start))]
    [HarmonyPostfix]
    public static void OnMeetingStartPostfix()
    {
        EnsureActiveOpportunistsLoaded();
        foreach (var opp in OpportunistRole.ActiveOpportunists.Values)
        {
            opp.CurrentMeetingTargetId = null;
            opp.VotedThisMeeting = false;
            opp.WildcardActiveThisMeeting = false;
            opp.PendingWildcardSkip = false;
        }
    }

    [HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.VotingComplete))]
    [HarmonyPostfix]
    public static void OnVotingCompletePostfix(MeetingHud __instance, Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<MeetingHud.VoterState> states)
    {
        if (states == null || states.Length == 0)
        {
            return;
        }

        if (AmongUsClient.Instance == null || !AmongUsClient.Instance.AmHost)
        {
            return;
        }

        EnsureActiveOpportunistsLoaded();

        foreach (var opp in OpportunistRole.ActiveOpportunists.Values)
        {
            if (opp.MetThreshold || opp.Player == null)
            {
                continue;
            }

            var oppId = opp.Player.PlayerId;
            var votesAdded = 0;

            if (opp.WildcardActiveThisMeeting && OpportunistSkipped(states, oppId))
            {
                votesAdded += CountSkipVotes(states, oppId);
                votesAdded += CountSkipVotes(KnightedEvents.ExtraKnightVotes, oppId);
            }
            else
            {
                if (opp.WildcardActiveThisMeeting && PlayerControl.LocalPlayer != null)
                {
                    RpcRefundOpportunistWildcard(PlayerControl.LocalPlayer, oppId);
                }

                byte? rawTarget = null;
                foreach (var state in states)
                {
                    if (state.VoterId == oppId && !state.SkippedVote && state.VotedForId < 250)
                    {
                        rawTarget = state.VotedForId;
                        break;
                    }
                }

                if (!rawTarget.HasValue)
                {
                    continue;
                }

                var oppTarget = ApplyActiveSwaps(rawTarget.Value);

                votesAdded += CountVotesOnTarget(states, oppId, oppTarget);
                votesAdded += CountVotesOnTarget(KnightedEvents.ExtraKnightVotes, oppId, oppTarget);
            }

            var maxPerMeeting = (int)OptionGroupSingleton<OpportunistOptions>.Instance.MaxVotesPerMeeting;
            votesAdded = System.Math.Min(votesAdded, maxPerMeeting);

            if (votesAdded == 0)
            {
                continue;
            }

            opp.VotesCollected += votesAdded;
            DivaniModsPlugin.Instance.Log.LogInfo($"[Opportunist] opp={oppId} collected +{votesAdded} (total={opp.VotesCollected})");

            if (PlayerControl.LocalPlayer != null)
            {
                RpcSyncOpportunistVotes(PlayerControl.LocalPlayer, oppId, opp.VotesCollected);
            }
        }
    }

    [RegisterEvent]
    public static void OnBeforeVote(BeforeVoteEvent evt)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null)
        {
            return;
        }

        if (!TryGetOpportunist(local.PlayerId, out var opp))
        {
            return;
        }

        if (opp.WildcardButton == null || evt.VoteArea != opp.WildcardButton)
        {
            return;
        }

        evt.Cancel();

        if (opp.WildcardUsed || opp.WildcardActiveThisMeeting ||
            !OptionGroupSingleton<OpportunistOptions>.Instance.CanUseWildcard)
        {
            return;
        }

        RpcOpportunistWildcard(local, local.PlayerId);
        opp.PendingWildcardSkip = true;
    }

    [MethodRpc((uint)DivaniRpcCalls.OpportunistWildcard)]
    public static void RpcOpportunistWildcard(PlayerControl sender, byte opportunistId)
    {
        if (!TryGetOpportunist(opportunistId, out var opp))
        {
            return;
        }

        opp.WildcardActiveThisMeeting = true;
        opp.WildcardUsed = true;
    }


    [MethodRpc((uint)DivaniRpcCalls.OpportunistVotesSync)]
    public static void RpcSyncOpportunistVotes(PlayerControl sender, byte opportunistId, int votesCollected)
    {
        if (!TryGetOpportunist(opportunistId, out var opp))
        {
            return;
        }

        opp.VotesCollected = votesCollected;
    }

    private static int CountVotesOnTarget(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<MeetingHud.VoterState> states, byte oppId, byte target)
    {
        var count = 0;
        foreach (var state in states)
        {
            if (state.VoterId == oppId)
            {
                continue;
            }

            if (state.SkippedVote || state.VotedForId >= 250)
            {
                continue;
            }

            if (state.VotedForId != target)
            {
                continue;
            }

            count++;
        }
        return count;
    }

    private static int CountVotesOnTarget(System.Collections.Generic.IEnumerable<CustomVote> votes, byte oppId, byte target)
    {
        var count = 0;
        foreach (var vote in votes)
        {
            if (vote.Voter == oppId)
            {
                continue;
            }

            if (vote.Suspect >= 250)
            {
                continue;
            }

            if (vote.Suspect != target)
            {
                continue;
            }

            count++;
        }
        return count;
    }


    private const byte SkipVoteId = 253;

    private static bool OpportunistSkipped(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<MeetingHud.VoterState> states, byte oppId)
    {
        foreach (var state in states)
        {
            if (state.VoterId == oppId && (state.SkippedVote || state.VotedForId == SkipVoteId))
            {
                return true;
            }
        }
        return false;
    }

    [MethodRpc((uint)DivaniRpcCalls.OpportunistWildcardRefund)]
    public static void RpcRefundOpportunistWildcard(PlayerControl sender, byte opportunistId)
    {
        if (!TryGetOpportunist(opportunistId, out var opp))
        {
            return;
        }

        opp.WildcardActiveThisMeeting = false;
        opp.WildcardUsed = false;
    }

    private static int CountSkipVotes(Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<MeetingHud.VoterState> states, byte oppId)
    {
        var count = 0;
        foreach (var state in states)
        {
            if (state.VoterId == oppId)
            {
                continue;
            }

            if (!state.SkippedVote && state.VotedForId != SkipVoteId)
            {
                continue;
            }

            count++;
        }
        return count;
    }

    private static int CountSkipVotes(System.Collections.Generic.IEnumerable<CustomVote> votes, byte oppId)
    {
        var count = 0;
        foreach (var vote in votes)
        {
            if (vote.Voter == oppId)
            {
                continue;
            }

            if (vote.Suspect != SkipVoteId)
            {
                continue;
            }

            count++;
        }
        return count;
    }


    private static byte ApplyActiveSwaps(byte playerId)
    {
        foreach (var swapper in CustomRoleUtils.GetActiveRolesOfType<SwapperRole>())
        {
            if (swapper == null || swapper.Player == null)
            {
                continue;
            }

            if (swapper.Player.HasDied())
            {
                continue;
            }

            var swap1 = swapper.Swap1;
            var swap2 = swapper.Swap2;
            if (swap1 == null || swap2 == null)
            {
                continue;
            }

            var s1 = swap1.PlayerId;
            var s2 = swap2.PlayerId;

            if (playerId == s1)
            {
                playerId = s2;
            }
            else if (playerId == s2)
            {
                playerId = s1;
            }
        }
        return playerId;
    }

    [HarmonyPatch(typeof(ExileController), nameof(ExileController.WrapUp))]
    [HarmonyPostfix]
    public static void OnExileWrapUpPostfix()
    {
        TryLockInWin();

        foreach (var opp in OpportunistRole.ActiveOpportunists.Values)
        {
            opp.CurrentMeetingTargetId = null;
            opp.VotedThisMeeting = false;
            opp.WildcardActiveThisMeeting = false;
            opp.PendingWildcardSkip = false;
            opp.WildcardButton = null;
        }
    }

    [RegisterEvent]
    public static void OnEjection(EjectionEvent _)
    {
        TryLockInWin();
    }

    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent evt)
    {
        if (evt.TriggeredByIntro)
        {
            return;
        }


        TryLockInWin();

        foreach (var opp in OpportunistRole.ActiveOpportunists.Values)
        {
            opp.CurrentMeetingTargetId = null;
            opp.VotedThisMeeting = false;
            opp.WildcardActiveThisMeeting = false;
            opp.PendingWildcardSkip = false;
            opp.WildcardButton = null;
        }
    }

    private static void TryLockInWin()
    {
        if (!AmongUsClient.Instance || !AmongUsClient.Instance.AmHost)
        {
            return;
        }

        var needed = (int)OptionGroupSingleton<OpportunistOptions>.Instance.VotesNeeded;

        foreach (var opp in OpportunistRole.ActiveOpportunists.Values)
        {
            if (opp.MetThreshold || opp.Player == null)
            {
                continue;
            }

            if (opp.VotesCollected < needed)
            {
                continue;
            }

            opp.MetThreshold = true;
            opp.AboutToWin = true;

            if (PlayerControl.LocalPlayer != null)
            {
                RpcSyncOpportunistWin(PlayerControl.LocalPlayer, opp.Player.PlayerId, opp.VotesCollected);
            }
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.OpportunistWin)]
    public static void RpcSyncOpportunistWin(PlayerControl sender, byte opportunistId, int votesCollected)
    {
        if (!TryGetOpportunist(opportunistId, out var opp))
        {
            return;
        }

        opp.VotesCollected = votesCollected;
        opp.MetThreshold = true;
        opp.AboutToWin = true;
    }
}
