using System.Globalization;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MiraAPI;
using MiraAPI.PluginLoading;
using MiraAPI.Translation;
using Reactor;
using Reactor.Networking;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using DivaniMods.Achievements;
using DivaniMods.Assets;
using DivaniMods.Modules.Localization;
using DivaniMods.Patches;
using DivaniMods.Patches.WinConditions;
using MiraAPI.Roles;
using TownOfUs.Patches;
using DivaniMods.Utilities;

namespace DivaniMods;

[BepInAutoPlugin("com.divani.mods", "Divani Mods", "1.5.3")]
[BepInProcess("Among Us.exe")]
[BepInDependency(ReactorPlugin.Id)]
[BepInDependency(MiraApiPlugin.Id)]
[BepInDependency(TownOfUsPlugin.Id)]
[BepInDependency("com.edgetel.perfectcomms", BepInDependency.DependencyFlags.SoftDependency)]
[ReactorModFlags(ModFlags.RequireOnAllClients)]
public partial class DivaniModsPlugin : BasePlugin, IMiraPlugin
{
    public static DivaniModsPlugin Instance { get; private set; } = null!;

    public static CultureInfo Culture => TownOfUs.TownOfUsPlugin.Culture;

    public static bool IsDevBuild => false;

    public string OptionsTitleText => "Divani Mods";

    public ConfigFile GetConfigFile() => Config;

    public Harmony Harmony { get; } = new(Id);

    public override void Load()
    {
        Instance = this;
        ReactorCredits.Register("Divani Mods", Version, IsDevBuild, ReactorCredits.AlwaysShow);
        DivaniLocale.Register();
        DivaniAchievementManager.Initialize();

        Harmony.PatchAll();
        FragileTownOfUsButtonPatch.Initialize(Harmony);
        NullifiedPatch.Initialize(Harmony);
        SniperSerialKillerKill.Initialize(Harmony);
        DutchMemeSoundpackPatch.Register(Harmony);
        VersionDisplay.Register();
        DivaniModAnnouncementPatch.EnsureLoaded();

        WinConditionRegistry.Register(new BetrayerWinCondition());
        WinConditionRegistry.Register(new ThiefQuotaDrawWinCondition());
        WinConditionRegistry.Register(new InnocentLoverWinCondition());

        if (!IL2CPPChainloader.Instance.Plugins.ContainsKey("com.edgetel.perfectcomms"))
            return;

        PerfectCommsVoiceIntegration.Register();
    }
}

[HarmonyPatch(typeof(MiraAPI.Patches.Options.MenuState), "UpdateUi")]
public static class DivaniRolesModifiersLayoutPatch
{
    public static void Postfix(MiraAPI.Patches.Options.MenuState __instance)
    {
        if (__instance.CurrentModIdx == 0 || __instance.CurrentMod.MiraPlugin is not DivaniModsPlugin)
        {
            return;
        }

        var menu = __instance.GetComponent<GameSettingMenu>();
        var parent = menu.RoleSettingsButton.transform.parent;
        var largeRoles = menu.RoleSettingsButton.gameObject;
        var largeModifiers = parent.Find("ModifiersButton");
        var smallRoles = parent.Find("SmallRolesButton");
        var smallModifiers = parent.Find("SmallModifiersButton");
        if (!largeRoles.activeSelf || !largeModifiers || !largeModifiers.gameObject.activeSelf ||
            !smallRoles || !smallModifiers)
        {
            return;
        }

        // Same positions MiraAPI uses for its own half-width buttons.
        var row = largeRoles.transform.localPosition;
        smallRoles.localPosition = new UnityEngine.Vector3(-3.65f, row.y, row.z);
        smallModifiers.localPosition = new UnityEngine.Vector3(-2.27f, row.y, row.z);

        largeRoles.SetActive(false);
        largeModifiers.gameObject.SetActive(false);
        smallRoles.gameObject.SetActive(true);
        smallModifiers.gameObject.SetActive(true);
    }
}
