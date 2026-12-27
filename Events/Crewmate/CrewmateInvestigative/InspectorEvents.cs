using System.Linq;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Modifiers;
using DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Extensions;

namespace DivaniMods.Events.Crewmate.CrewmateInvestigative;

public static class InspectorEvents
{
    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent evt)
    {
        
    }
    
    [RegisterEvent]
    public static void OnMeetingStart(StartMeetingEvent evt)
    {
        if (!PlayerControl.LocalPlayer.IsHost())
        {
            return;
        }

        foreach (var inspecting in ModifierUtils.GetPlayersWithModifier<InspectorToBePublishedModifier>().ToList())
        {
            inspecting.TryGetModifier<InspectorToBePublishedModifier>(out var mod);

            if (inspecting.Data is null || inspecting.Data.IsDead)
            {
                inspecting.RpcRemoveModifier<InspectorToBePublishedModifier>();
                continue;
            }

            InspectorRole.RpcInspectorPublish(inspecting, mod.publishRoleId);

            inspecting.RpcRemoveModifier<InspectorToBePublishedModifier>();
        }
    }
}