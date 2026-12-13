using System.Linq;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Extensions;
using TownOfUs.Utilities;
using MiraAPI.Utilities;
using MiraAPI.Events.Vanilla.Player;
using Il2CppSystem.Runtime.InteropServices;
using DivaniMods.Roles.Impostor.ImpostorPower;

namespace DivaniMods.Events.Impostor.ImpostorPower;

public static class DisruptorEvents
{
    [RegisterEvent]
    public static void AfterMurderEvent(AfterMurderEvent evt)
    {
        if (evt.Source.Data?.Role is not DisruptorRole)
        {
            return;
        }

        if (MeetingHud.Instance) return;

        if (PlayerControl.LocalPlayer.IsHost())
        {
            DisruptorRole.SabRandom();
        }
    }
}