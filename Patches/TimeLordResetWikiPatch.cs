using System.Linq;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Crewmate.CrewmateSupport;
using HarmonyLib;
using MiraAPI.GameOptions;
using MiraAPI.Roles;
using MiraAPI.Translation;
using TownOfUs.Roles.Crewmate;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(TimeLordRole), nameof(TimeLordRole.WikiAbilities), MethodType.Getter)]
public static class TimeLordResetWikiPatch
{
    [HarmonyPostfix]
    public static void AppendResetAbility(ref List<AdvancedWikiAbilityDescription> __result)
    {
        var options = OptionGroupSingleton<ClockstopperAbilityOptions>.Instance;
        if (!options.Enabled)
        {
            return;
        }

        var name = MiraLocaleManager.Get("DivaniMods.Role.ClockstopperAbility.Button", "Reset");
        if (__result.Any(a => a.Name == name))
        {
            return;
        }

        var isTaskMode = options.TriggerMode.Value == ClockstopperTriggerMode.TasksCompleted;
        var abilityType = isTaskMode
            ? MiraLocaleManager.Get("MiraApi.AbilityType.Indirect", "Indirect Ability")
            : MiraLocaleManager.Get("MiraApi.AbilityType.Basic", "Ability");
        var description = isTaskMode
            ? MiraLocaleManager.Get(
                "DivaniMods.Role.ClockstopperAbility.TasksWikiDescription",
                "Automatically resets the cooldowns of opposing players after completing tasks. Ends their active effects and resets their buttons and kill timer to full cooldown.")
            : MiraLocaleManager.Get(
                "DivaniMods.Role.ClockstopperAbility.WikiDescription",
                "Reset the cooldowns of opposing players. Ends their active effects and resets their buttons and kill timer to full cooldown.");

        __result.Add(new AdvancedWikiAbilityDescription(
            name,
            abilityType,
            description,
            DivaniAssets.ResetButton));
    }
}
