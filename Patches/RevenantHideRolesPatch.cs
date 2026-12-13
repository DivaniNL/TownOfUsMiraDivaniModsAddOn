using HarmonyLib;
using MiraAPI.GameOptions;
using DivaniMods.Options;
using DivaniMods.Roles.Impostor.ImpostorAfterlife;
using TownOfUs.Utilities;

namespace DivaniMods.Patches;

public static class RevenantHideRolesPatch
{
    public static void UpdateHiddenRoles()
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data == null || local.Data.Role is not RevenantRole)
        {
            return;
        }

        if (OptionGroupSingleton<SummonerOptions>.Instance.RevenantSeesRoles)
        {
            return;
        }

        foreach (var pc in PlayerControl.AllPlayerControls)
        {
            if (!ShouldHide(pc))
            {
                continue;
            }

            var nameText = pc.cosmetics != null ? pc.cosmetics.nameText : null;
            if (nameText != null && nameText.text != pc.Data.PlayerName)
            {
                nameText.text = pc.Data.PlayerName;
            }
        }

        if (MeetingHud.Instance != null)
        {
            foreach (var pva in MeetingHud.Instance.playerStates)
            {
                if (pva == null || pva.NameText == null)
                {
                    continue;
                }

                var target = GameData.Instance != null ? GameData.Instance.GetPlayerById(pva.PlayerId)?.Object : null;
                if (ShouldHide(target) && pva.NameText.text != target!.Data.PlayerName)
                {
                    pva.NameText.text = target.Data.PlayerName;
                }
            }
        }
    }

    private static bool ShouldHide(PlayerControl? pc)
    {
        return pc != null && pc.Data != null && !pc.HasDied() && !pc.IsImpostorAligned();
    }
}
