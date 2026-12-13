using Reactor.Networking.Attributes;
using Reactor.Utilities;
using DivaniMods.Buttons.Impostor.ImpostorKilling;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Networking.Impostor.ImpostorKilling;

public static class DeathnoteRpc
{
    [MethodRpc((uint)DivaniRpcCalls.DeathnoteNotePlayer)]
    private static void RpcNotePlayerInternal(PlayerControl sender, byte targetId)
    {
        if (sender == null)
            return;

        var button = DeathnoteButton.Instance;
        if (button != null)
        {
            button.AddNote(targetId);
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.DeathnoteClearNotes)]
    private static void RpcClearNotesInternal(PlayerControl sender)
    {
        var button = DeathnoteButton.Instance;
        button?.ClearNotes();
    }

    [MethodRpc((uint)DivaniRpcCalls.DeathnoteTriggerNotes)]
    private static void RpcTriggerNotesInternal(PlayerControl sender, byte ownerId)
    {
        if (sender == null)
            return;

        var button = DeathnoteButton.Instance;
        if (button == null || button.NotedPlayers.Count == 0)
            return;

        var targetIds = button.NotedPlayers.ToArray();
        button.ClearNotes();

        if (AmongUsClient.Instance != null && AmongUsClient.Instance.AmHost && GameData.Instance != null)
        {
            foreach (var targetId in targetIds)
            {
                var target = GameData.Instance.GetPlayerById(targetId)?.Object;
                if (target != null && target.Data is { IsDead: false })
                {
                    sender.RpcMurderPlayer(target, true);
                }
            }
        }

        if (sender.AmOwner)
        {
            var colorHex = ColorUtility.ToHtmlStringRGB(DivaniColors.Deathnote);
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                $"<b><color=#{colorHex}>{MiraLocaleManager.Get("DivaniMods.Role.Deathnote.Notification.NotesTriggered", "Your notes have been triggered!")}</color></b>",
                Color.white,
                new Vector3(0f, 1f, -20f),
                spr: DivaniAssets.DeathnoteIcon.LoadAsset());
        }
    }

    public static void RpcNotePlayer(PlayerControl sender, byte targetId) => RpcNotePlayerInternal(sender, targetId);
    public static void RpcClearNotes(PlayerControl sender) => RpcClearNotesInternal(sender);
    public static void RpcTriggerNotes(PlayerControl sender, byte ownerId) => RpcTriggerNotesInternal(sender, ownerId);
}