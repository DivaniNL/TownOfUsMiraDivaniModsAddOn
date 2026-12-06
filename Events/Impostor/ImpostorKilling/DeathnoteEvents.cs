using MiraAPI.Events;
using MiraAPI.Events.Mira;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using DivaniMods.Buttons.Impostor.ImpostorKilling;
using DivaniMods.Networking.Impostor.ImpostorKilling;
using DivaniMods.Options.Roles.Impostor.ImpostorKilling;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using TownOfUs.Roles;

namespace DivaniMods.Events.Impostor.ImpostorKilling;

public static class DeathnoteEvents
{
    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent _)
    {
        var button = DeathnoteButton.Instance;
        button?.ClearNotes();

        if (PlayerControl.LocalPlayer?.Data?.Role is DeathnoteRole)
        {
            var maxNotes = (int)OptionGroupSingleton<DeathnoteOptions>.Instance.MaxNotes;
            button?.SetUses(maxNotes);
        }
    }

    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent evt)
    {
        if (evt.Target?.AmOwner == true && evt.Target.Data?.Role is DeathnoteRole)
        {
            var opts = OptionGroupSingleton<DeathnoteOptions>.Instance;
            if (opts.SuicideTriggersNotes || evt.Source != evt.Target)
            {
                DeathnoteRpc.RpcTriggerNotes(evt.Target, evt.Target.PlayerId);
            }
        }
    }

    [RegisterEvent]
    public static void OnEjection(EjectionEvent evt)
    {
        var exiled = evt.ExileController?.initData?.networkedPlayer?.Object;
        if (exiled?.AmOwner == true && exiled.Data?.Role is DeathnoteRole)
        {
            var opts = OptionGroupSingleton<DeathnoteOptions>.Instance;
            if (opts.NotesRevealedOnDeath)
            {
                DeathnoteRpc.RpcTriggerNotes(exiled, exiled.PlayerId);
            }
        }
    }

    [RegisterEvent]
    public static void OnPlayerDisconnect(PlayerLeaveEvent evt)
    {
        if (evt.ClientData.Character?.Data?.Role is DeathnoteRole)
        {
            DeathnoteButton.Instance?.ClearNotes();
        }
    }
}