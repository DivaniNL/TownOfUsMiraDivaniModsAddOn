using HarmonyLib;
using DivaniMods.Assets;
using TownOfUs.Modules.Wiki;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(IngameWikiMinigame))]
public static class DivaniWikiTermsPatch
{
    private const string TitleKey = "DivaniTermsTitle";
    private const string DescKey = "DivaniTermsDesc";

    [HarmonyPatch("Awake")]
    [HarmonyPostfix]
    public static void AwakePostfix(IngameWikiMinigame __instance)
    {
        // RegisterLocale();
        AddTerm(__instance);
    }

    private static void AddTerm(IngameWikiMinigame instance)
    {
        if (instance == null || instance._activeTerms == null)
        {
            return;
        }

        if (instance._activeTerms.Any(x => x.Title == TitleKey))
        {
            return;
        }

        instance._activeTerms.Add(new TermWikiInfo(TitleKey, DescKey, DivaniAssets.ModNewsLogo));
    }

    // Implemented through Localization 
    // public static void RegisterLocale()
    // {
    //     if (!MiraLocaleManager.Locale.TryGetValue(MiraLanguage.English, out var english))
    //     {
    //         english = new Dictionary<string, string>();
    //         MiraLocaleManager.Locale[MiraLanguage.English] = english;
    //     }

    //     english.TryAdd(TitleKey, "DivaniMods Symbols");
    //     english.TryAdd(DescKey,
    //         "These symbols are the custom symbols from DivaniMods. " +
    //         $"\n• Players marked by the Locator are shown with <b>{LocatorRole.LocatorColor.ToTextColor()}※</color></b>" +
    //     );
    // }
}
