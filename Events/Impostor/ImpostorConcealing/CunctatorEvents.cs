using System.Collections;
using InnerNet;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using Reactor.Utilities;
using DivaniMods.Options.Roles.Impostor.ImpostorConcealing;
using DivaniMods.Roles.Impostor.ImpostorConcealing;
using TownOfUs.Patches.Options;
using UnityEngine;

namespace DivaniMods.Events.Impostor.ImpostorConcealing;

public static class CunctatorEvents
{
    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent evt)
    {
        var victimInfo = evt.Target.Data;
        if (evt.Source.Data?.Role is not CunctatorRole || evt.DeadBody == null || victimInfo == null)
        {
            return;
        }

        var delay = OptionGroupSingleton<CunctatorOptions>.Instance.BodyDelay;
        if (delay <= 0f)
        {
            return;
        }

        var body = evt.DeadBody;
        VitalsBodyPatches.AddMissingPlayer(victimInfo);
        body.gameObject.SetActive(false);
        Coroutines.Start(RevealBodyAfterDelay(body, victimInfo, delay));
    }

    private static IEnumerator RevealBodyAfterDelay(DeadBody body, NetworkedPlayerInfo victimInfo, float delay)
    {
        yield return new WaitForSeconds(delay);
        VitalsBodyPatches.RemoveMissingPlayer(victimInfo);
        if (Minigame.Instance is VitalsMinigame vitals)
        {
            foreach (var panel in vitals.GetComponentsInChildren<VitalsPanel>(true))
            {
                if (panel == null || panel.PlayerInfo == null || panel.PlayerInfo.PlayerId != victimInfo.PlayerId)
                {
                    continue;
                }

                if (victimInfo.IsDead)
                {
                    panel.SetDead();
                }
                else if (victimInfo.Disconnected)
                {
                    panel.SetDisconnected();
                }
                else
                {
                    panel.SetAlive();
                }
            }
        }

        if (body != null)
        {
            body.gameObject.SetActive(true);
        }
    }
}
