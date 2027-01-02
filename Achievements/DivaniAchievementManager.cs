using System.Reflection;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using UnityEngine;

namespace DivaniMods.Achievements;

public static class DivaniAchievementManager
{
    private const string PrefKeyPrefix = "DivaniMods.Achievement.";
    private const string ModName = "Divani Mods";

    private static bool _initialized;
    private static bool _apiAvailable;
    private static MethodInfo? _unlockMethod;
    private static FieldInfo? _unlockedField;
    private static readonly Dictionary<string, object> RegisteredAchievements = new(StringComparer.Ordinal);

    public static void Initialize()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        TryRegisterWithAchievementsApi();
    }

    public static bool IsUnlocked(string key)
    {
        if (_apiAvailable && _unlockedField != null && RegisteredAchievements.TryGetValue(key, out var achievement))
        {
            return _unlockedField.GetValue(achievement) is true;
        }

        return PlayerPrefs.GetInt(PrefKey(key), 0) == 1;
    }

    public static void Unlock(string key)
    {
        if (IsUnlocked(key))
        {
            return;
        }

        if (!_apiAvailable || _unlockMethod == null || !RegisteredAchievements.TryGetValue(key, out var achievement))
        {
            DivaniModsPlugin.Instance.Log.LogWarning($"[Achievements] Cannot show native toast for '{key}': AchievementsAPI unavailable or achievement not registered.");
            return;
        }

        try
        {
            _unlockMethod.Invoke(achievement, [true, true]);
            DivaniModsPlugin.Instance.Log.LogInfo($"[Achievements] Unlocked '{key}' via AchievementsAPI.");
        }
        catch (Exception ex)
        {
            DivaniModsPlugin.Instance.Log.LogWarning($"[Achievements] Failed to unlock '{key}' via AchievementsAPI: {ex.Message}");
        }
    }

    private static void TryRegisterWithAchievementsApi()
    {
        try
        {
            var apiAssembly = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(a => string.Equals(a.GetName().Name, "AchievementsAPI", StringComparison.Ordinal));
            if (apiAssembly == null)
            {
                DivaniModsPlugin.Instance.Log.LogInfo("[Achievements] AchievementsAPI not loaded; using fallback notifications.");
                return;
            }

            var managerType = apiAssembly.GetType("AchievementsAPI.API.AchievementsManager");
            var softTabType = apiAssembly.GetType("AchievementsAPI.API.SoftAchievementsTab");
            var tabBaseType = apiAssembly.GetType("AchievementsAPI.API.AchievementsTab");
            var baseAchType = apiAssembly.GetType("AchievementsAPI.API.BaseAchievement");
            var runtimeAchType = apiAssembly.GetType("AchievementsAPI.API.RuntimeAchievement");
            var toastTimingEnum = apiAssembly.GetType("AchievementsAPI.API.AchToastTiming");

            if (managerType == null || softTabType == null || tabBaseType == null ||
                baseAchType == null || runtimeAchType == null)
            {
                DivaniModsPlugin.Instance.Log.LogWarning("[Achievements] AchievementsAPI types missing; using fallback notifications.");
                return;
            }

            var registerTab = managerType.GetMethod("RegisterTab", BindingFlags.Public | BindingFlags.Static, [tabBaseType]);
            var registerAchievement = tabBaseType.GetMethod("RegisterAchievement", BindingFlags.Public | BindingFlags.Instance, [baseAchType]);
            _unlockMethod = baseAchType.GetMethod("Unlock", BindingFlags.Public | BindingFlags.Instance, [typeof(bool), typeof(bool)]);
            _unlockedField = baseAchType.GetField("Unlocked", BindingFlags.Public | BindingFlags.Instance);

            var tabCtor = softTabType.GetConstructor([
                typeof(string),
                typeof(Color?),
                typeof(Sprite),
                typeof(string),
                typeof(string),
                typeof(Func<Sprite>)
            ]);

            var achCtor = runtimeAchType.GetConstructor([
                typeof(string),
                typeof(string),
                typeof(Sprite),
                typeof(int),
                typeof(bool),
                typeof(bool),
                typeof(Assembly),
                typeof(string[])
            ]);

            if (registerTab == null || registerAchievement == null || _unlockMethod == null ||
                tabCtor == null || achCtor == null)
            {
                DivaniModsPlugin.Instance.Log.LogWarning("[Achievements] AchievementsAPI method signatures did not match; using fallback notifications.");
                return;
            }

            var iconField = runtimeAchType.GetField("IconProvider", BindingFlags.Public | BindingFlags.Instance);
            var subIconField = runtimeAchType.GetField("MenuSubIconProvider", BindingFlags.Public | BindingFlags.Instance);
            var subIconTooltipField = runtimeAchType.GetField("MenuSubIconTooltipProvider", BindingFlags.Public | BindingFlags.Instance);
            var toastTimingField = baseAchType.GetField("ToastTiming", BindingFlags.Public | BindingFlags.Instance);
            var onGameEndTiming = toastTimingEnum != null ? Enum.Parse(toastTimingEnum, "OnGameEnd") : null;

            var thisAssembly = typeof(DivaniAchievementManager).Assembly;
            var modIconFunc = new Func<Sprite>(() => TryLoadSprite(DivaniAssets.ModNewsLogo)!);
            var tabs = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            foreach (var spec in DivaniAchievements.All)
            {
                if (!tabs.TryGetValue(spec.Tab, out var tab))
                {
                    var (categoryId, tabColor, tabIcon) = GetTabMetadata(spec.Tab);
                    tab = tabCtor.Invoke([spec.Tab, tabColor, tabIcon, categoryId, ModName, modIconFunc]);
                    registerTab.Invoke(null, [tab]);
                    tabs[spec.Tab] = tab;
                }

                var achName = MiraLocaleManager.Get(spec.NameKey);
                var achDesc = MiraLocaleManager.Get(spec.DescriptionKey);
                var tags = new[] { ModName, spec.Tab, spec.RoleName };

                var ach = achCtor.Invoke([
                    achName,
                    achDesc,
                    null!,
                    0,      // rarity
                    false,  // hidden
                    false,  // hideRarity
                    thisAssembly,
                    tags
                ]);

                var capturedSpec = spec;
                iconField?.SetValue(ach, new Func<Sprite>(() => TryLoadSprite(capturedSpec.Icon) ?? TryLoadSprite(capturedSpec.RoleIcon)!));
                subIconField?.SetValue(ach, new Func<Sprite>(() => TryLoadSprite(capturedSpec.RoleIcon)!));
                subIconTooltipField?.SetValue(ach, new Func<string>(() => capturedSpec.RoleName));
                if (spec.DeferToastToGameEnd && onGameEndTiming != null)
                {
                    toastTimingField?.SetValue(ach, onGameEndTiming);
                }

                registerAchievement.Invoke(tab, [ach]);
                RegisteredAchievements[spec.Key] = ach;
            }

            _apiAvailable = true;
            DivaniModsPlugin.Instance.Log.LogInfo($"[Achievements] Registered {RegisteredAchievements.Count} achievements across {tabs.Count} tab(s) with AchievementsAPI.");
        }
        catch (Exception ex)
        {
            _apiAvailable = false;
            DivaniModsPlugin.Instance.Log.LogWarning($"[Achievements] Failed to register with AchievementsAPI: {ex}");
        }
    }

    private static (string CategoryId, Color? TabColor, Sprite? Icon) GetTabMetadata(string tab)
    {
        return tab switch
        {
            "Crewmate" => ("crewmate", new Color32(140, 255, 255, 255), TryLoadSprite(DivaniAssets.ClockstopperIcon)),
            "Impostor" => ("impostor", new Color32(255, 25, 25, 255), TryLoadSprite(DivaniAssets.BookieIcon)),
            "Neutral" => ("neutral", new Color32(216, 184, 90, 255), TryLoadSprite(DivaniAssets.OpportunistIcon)),
            _ => ("general", new Color32(200, 200, 200, 255), TryLoadSprite(DivaniAssets.ClockstopperIcon)),
        };
    }

    private static Sprite? TryLoadSprite(LoadableAsset<Sprite> asset)
    {
        try
        {
            return asset.LoadAsset();
        }
        catch
        {
            return null;
        }
    }

    private static string PrefKey(string key) => $"{PrefKeyPrefix}{key}";
}
