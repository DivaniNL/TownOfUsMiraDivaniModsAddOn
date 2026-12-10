using HarmonyLib;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Patches;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Modifiers.Game.Alliance;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Modifiers.Impostor.Venerer;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Options.Maps;
using TownOfUs.Options.Roles.Impostor;
using TownOfUs.Patches;
using TownOfUs.Utilities.Appearances;
using DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(LogicOptions), nameof(LogicOptions.GetPlayerSpeedMod))]
public static class SpeedPatch
{
    public static void Postfix(PlayerControl pc, ref float __result)
    {
        __result *= TownOfUsMapOptions.GetMapBasedSpeedMultiplier();
        __result *= EgotistModifier.SpeedMultiplier;
        if (!(TownOfUs.Patches.HudManagerPatches.CamouflageCommsEnabled &&
             OptionGroupSingleton<AdvancedSabotageOptions>.Instance.HidePlayerSpeedInCamo))
        {
            __result *= pc.GetAppearance().Speed;
        }

        if (pc.HasModifier<ChameleonCamouflageModifier>())
        {
            __result *= OptionGroupSingleton<ChameleonOptions>.Instance.CamouflageSpeedBoost.Value;
        }
    }
}