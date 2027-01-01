using HarmonyLib;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(MeetingHud), nameof(MeetingHud.Update))]
public static class DecryptorInputPatches
{
    public static void Postfix() => DecryptorRole.HandleLetterInput();
}
