using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using MiraAPI.Translation;
using TownOfUs.Extensions;
using TownOfUs.Utilities;

namespace DivaniMods.Modules.Localization;

public static class CipherNames
{
    private static readonly Dictionary<(Assembly, string), Dictionary<string, string>> Cache = new();

    public static string Get(RoleBehaviour role)
    {
        var type = role.GetType();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var id = type.GetProperty("IdPart", flags)?.GetValue(role) as string
                 ?? (type.Name.EndsWith("Role") ? type.Name[..^4] : type.Name);
        var section = type.Name.StartsWith("Hns") ? "HideAndSeek.Role"
            : type.Name.StartsWith("Polus") ? "TownOfPolus.Role"
            : "Role";
        var suffix = $".{section}.{id}";

        var current = MiraLocaleManager.CurrentLanguage;
        var languages = new List<string> { MiraLocaleManager.LangList.GetValueOrDefault(current, "en_US") };
        if (current == MiraLanguage.Spanish) languages.Add("es_419");
        languages.Add("en_US");

        foreach (var language in languages)
        {
            var match = Load(type.Assembly, language).FirstOrDefault(x =>
                x.Key.EndsWith(suffix) && x.Key.IndexOf('.') == x.Key.Length - suffix.Length);

            if (match.Value != null && !match.Value.StartsWith("@")) return match.Value;
        }

        return role.GetRoleName();
    }

    private static Dictionary<string, string> Load(Assembly assembly, string language)
    {
        if (Cache.TryGetValue((assembly, language), out var names)) return names;
        names = new();

        var resource = assembly.GetManifestResourceNames()
            .FirstOrDefault(r => r.EndsWith($".Resources.Locale.{language}.xml"));

        if (resource != null)
        {
            using var stream = assembly.GetManifestResourceStream(resource)!;
            foreach (var node in XDocument.Load(stream).Descendants("string"))
            {
                var key = (string?)node.Attribute("name");
                if (key != null) names[key] = node.Value;
            }
        }

        return Cache[(assembly, language)] = names;
    }
}
