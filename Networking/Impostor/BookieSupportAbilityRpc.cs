using DivaniMods.Buttons.Impostor.ImpostorSupport;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Roles.Impostor.ImpostorSupport;
using MiraAPI.Events;
using MiraAPI.GameOptions;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using TownOfUs.Events.Crewmate;
using TownOfUs.Events.TouEvents;
using TownOfUs.Modules;
using TownOfUs.Modules.Components;
using TownOfUs.Modules.TimeLord;
using TownOfUs.Options;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Impostor;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Networking.Impostor;

public static class BookieSupportAbilityRpc
{
    [MethodRpc((uint)DivaniRpcCalls.BookieCleanBody)]
    public static void RpcCleanBody(PlayerControl player, byte bodyId)
    {
        if (player == null)
        {
            return;
        }

        if (LobbyBehaviour.Instance)
        {
            MiscUtils.RunAnticheatWarning(player);
            return;
        }

        if (player.Data?.Role is not BookieRole ||
            !BookieSupportAbilityButton.HasAbility(player, BookieSupportAbility.JanitorClean))
        {
            return;
        }

        var body = TimeLordBodyManager.FindDeadBodyIncludingInactive(bodyId) ??
                   UnityEngine.Object.FindObjectsOfType<DeadBody>().FirstOrDefault(candidate =>
                       candidate && candidate.ParentId == bodyId);
        if (body == null)
        {
            DivaniModsPlugin.Instance?.Log.LogWarning(
                $"[Bookie] Could not find body {bodyId} for borrowed Janitor clean.");
            return;
        }

        MiraEventManager.InvokeEvent<TouAbilityEvent>(
            new TouAbilityEvent(AbilityType.JanitorClean, "No Information", player, body));

        var isHost = AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost;
        var uncleanBodiesOnRewind = OptionGroupSingleton<TimeLordOptions>.Instance.UncleanBodiesOnRewind;
        var appearance = (BodyVitalsMode)OptionGroupSingleton<GameMechanicOptions>.Instance
            .CleanedBodiesAppearance.Value;
        var shouldRecordForTimeLord = isHost
            ? uncleanBodiesOnRewind
            : uncleanBodiesOnRewind || TimeLordRewindSystem.MatchHasTimeLord();

        if (shouldRecordForTimeLord)
        {
            if (MiscUtils.PlayerById(bodyId) != null)
            {
                TimeLordEventHandlers.RecordBodyCleaned(
                    player,
                    body,
                    body.transform.position,
                    TimeLordBodyManager.CleanedBodySource.Janitor);
            }

            Coroutines.Start(TimeLordBodyManager.CoHideBodyForTimeLord(body, appearance));
        }
        else
        {
            Coroutines.Start(body.CoCleanCustom(appearance));
        }

        Coroutines.Start(CrimeSceneComponent.CoClean(body));
    }
}
