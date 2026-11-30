using HarmonyLib;
using DivaniMods.Roles.Impostor.ImpostorAfterlife;

namespace DivaniMods.Patches;

public static class RevenantHideVanillaVentButtonPatch
{
    public static void UpdateVentButton()
    {
        if (PlayerControl.LocalPlayer?.Data?.Role is not RevenantRole)
        {
            return;
        }

        if (!HudManager.InstanceExists) return;

        var ventButton = HudManager.Instance.ImpostorVentButton;
        if (ventButton != null)
        {
            ventButton.ToggleVisible(false);
        }
    }
}
