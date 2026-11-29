using HarmonyLib;
using MiraAPI;
using MiraAPI.Colors;
using MiraAPI.GameOptions;
using MiraAPI.LocalSettings;
using MiraAPI.Modifiers;
using DivaniMods.Modules;
using DivaniMods.Options;
using TownOfUs.Modifiers.Impostor.Venerer;
using TownOfUs.Modules;
using TownOfUs.Patches;
using TownOfUs.Utilities.Appearances;
using UnityEngine;

namespace DivaniMods.Patches;

public static class RainbowCamoCommsPatch
{
    private static int _lastRefreshFrame;

    public static void UpdateRainbow()
    {
        if (!OptionGroupSingleton<DivaniOptions>.Instance.RainbowCamoComms)
        {
            return;
        }

        if (LocalSettingsTabSingleton<DivaniLocalSettings>.Instance.DisableRainbowComms.Value)
        {
            return;
        }

        if (Time.frameCount - _lastRefreshFrame < 8)
        {
            return;
        }

        _lastRefreshFrame = Time.frameCount;

        var commsCamo = HudManagerPatches.CamouflageCommsEnabled;

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player == null || player.cosmetics == null)
            {
                continue;
            }

            if (!player.TryGetComponent<ModifierComponent>(out var modComp))
            {
                continue;
            }

            var isCommsCamo = commsCamo && player.GetAppearanceType() == TownOfUsAppearances.Camouflage;
            if (!isCommsCamo && !modComp.HasModifier<VenererCamouflageModifier>())
            {
                continue;
            }

            var body = player.cosmetics.currentBodySprite?.BodySprite;
            if (body != null)
            {
                SetRainbow(body);
            }
        }

        if (!commsCamo)
        {
            return;
        }

        foreach (var fakePlayer in FakePlayer.FakePlayers)
        {
            if (fakePlayer?.body == null)
            {
                continue;
            }

            var cosmetics = fakePlayer.body.GetComponentInChildren<CosmeticsLayer>();
            var body = cosmetics?.currentBodySprite?.BodySprite;
            if (body != null)
            {
                SetRainbow(body);
            }
        }
    }

    private static void SetRainbow(Renderer renderer)
    {
        var behaviour = renderer.gameObject.GetComponent<VariableColorBehaviour>()
                        ?? renderer.gameObject.AddComponent<VariableColorBehaviour>();
        behaviour.SetColor(TownOfUs.TownOfUsPlayerColors.Rainbow);
    }
}
