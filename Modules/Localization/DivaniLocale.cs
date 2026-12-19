using MiraAPI.Translation;

namespace DivaniMods.Modules.Localization;

public static class DivaniLocale
{
    public static void Register()
    {
        MiraLocaleManager.Register(DivaniModsPlugin.Id, typeof(DivaniModsPlugin).Assembly);
    }
}