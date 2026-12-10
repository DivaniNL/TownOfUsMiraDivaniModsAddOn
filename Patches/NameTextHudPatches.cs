using AmongUs.GameOptions;
using HarmonyLib;
using MiraAPI.Modifiers;
using TownOfUs;
using TownOfUs.Modules.Components;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(HudManagerHelper), "GetRoleNameText")]
public static class NameTextHudPatches
{
    public static void Postfix(PlayerControl player, ref (Color PlayerColor, string PlayerName) __result)
    {
        if (PlayerControl.LocalPlayer == null)
        {
            return;
        }
        
        var (playerColor, playerName) = __result;

        if (player.HasModifier<RitualistRitualizedModifier>() &&
             PlayerControl.LocalPlayer.IsImpostorAligned())
        {
            playerName += $"{TownOfUsColors.Impostor.ToTextColor()} #</color>";
        }

        if (PlayerControl.LocalPlayer.Data.Role is DecryptorRole)
        {
            if (player.Data.IsDead)
                return;

            if (player == PlayerControl.LocalPlayer)
                return;


            playerName += "\n";

            if (!DecryptorRole.KnownCharacters.TryGetValue(player.PlayerId, out var customText))
            {
                customText = [];
            }

            foreach (var letter in customText)
            {
                playerName += $"<size=80%>{DivaniColors.Decryptor.ToTextColor()} -<color=#FFFFFF>{letter}</color>- </color></size>";
            }
        }

        __result = (playerColor, playerName);
    }
}