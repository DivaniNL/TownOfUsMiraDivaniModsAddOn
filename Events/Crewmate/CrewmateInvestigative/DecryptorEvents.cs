using System.Linq;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Extensions;
using TownOfUs.Utilities;
using MiraAPI.Utilities;
using MiraAPI.Events.Vanilla.Player;
using Il2CppSystem.Runtime.InteropServices;

namespace DivaniMods.Events.Crewmate.CrewmateInvestigative;

public static class DecryptorEvents
{
    [RegisterEvent]
    public static void OnRoundStart(RoundStartEvent evt)
    {
        if (evt.TriggeredByIntro)
        {
            DecryptorRole.SnapshotSpawnRoles();
        }
    }
    
    [RegisterEvent]
    public static void OnTaskComplete(CompleteTaskEvent evt)
    {
        if (evt.Player == null || !evt.Player.AmOwner)
        {
            return;
        }

        if (evt.Player.Data?.Role is not DecryptorRole decryptor|| evt.Player.HasDied())
        {
            return;
        }

        DecryptorRole.TasksTowardCompletion++;

        if (DecryptorRole.TasksTowardCompletion >= (int)OptionGroupSingleton<DecryptorOptions>.Instance.TasksPerLetter.Value)
        {
            DecryptorRole.AddBonusGuess();

            DecryptorRole.TasksTowardCompletion = 0;
        }
    }
}