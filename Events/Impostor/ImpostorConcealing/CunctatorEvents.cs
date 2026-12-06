using System.Collections;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using Reactor.Utilities;
using DivaniMods.Options.Roles.Impostor.ImpostorConcealing;
using DivaniMods.Roles.Impostor.ImpostorConcealing;
using UnityEngine;

namespace DivaniMods.Events.Impostor.ImpostorConcealing;

public static class CunctatorEvents
{
    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent evt)
    {
        if (evt.Source.Data?.Role is not CunctatorRole || evt.DeadBody == null)
        {
            return;
        }

        var delay = OptionGroupSingleton<CunctatorOptions>.Instance.BodyDelay;
        if (delay <= 0f)
        {
            return;
        }

        var body = evt.DeadBody;
        body.gameObject.SetActive(false);
        Coroutines.Start(RevealBodyAfterDelay(body, delay));
    }

    private static IEnumerator RevealBodyAfterDelay(DeadBody body, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (body != null)
        {
            body.gameObject.SetActive(true);
        }
    }
}
