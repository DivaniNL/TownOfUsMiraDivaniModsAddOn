using AmongUs.GameOptions;
using HarmonyLib;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using TownOfUs;
using TownOfUs.Modules.Components;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;
using DivaniMods.Options.Roles.Impostor.ImpostorKilling;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using DivaniMods.Roles.Impostor.ImpostorKilling;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(MeetingHud))]
public static class MeetingHudTimerPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(MeetingHud.UpdateTimerText))]
    public static void Postfix(MeetingHud __instance)
    {
        var newText = string.Empty;
        if (!PlayerControl.LocalPlayer || !PlayerControl.LocalPlayer.Data ||
            PlayerControl.LocalPlayer.HasDied())
        {
            return;
        }

        switch (PlayerControl.LocalPlayer.Data.Role)
        {
            case InspectorRole insp:
                newText =
                    $"\n{insp.RoundInspects} / {(int)OptionGroupSingleton<InspectorOptions>.Instance.InspectsPerMeeting.Value} {MiraLocaleManager.Get("DivaniMods.Role.Inspector.Notification.InspectsRemaining")}";

                break;
            case RitualistRole rit:

                if (OptionGroupSingleton<RitualistOptions>.Instance.DeathType.Value == (int)RitualistRitualDeathType.InMeeting)
                {
                    newText =
                    $"\n{rit.StrikesLeft} / {(int)OptionGroupSingleton<RitualistOptions>.Instance.MaxEliminations.Value} {MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Notification.EliminationsRemaining")}";
                }

                break;
        }

        if (newText != string.Empty)
        {
            __instance.TimerText.text += $"<color=#FFFFFF>{newText}</color>";
        }
    }
}