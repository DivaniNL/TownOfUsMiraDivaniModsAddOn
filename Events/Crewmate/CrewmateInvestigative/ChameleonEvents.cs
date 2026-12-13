using System.Linq;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using DivaniMods.Buttons.Crewmate.CrewmateInvestigative;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;
using DivaniMods.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Extensions;
using TownOfUs.Utilities;
using MiraAPI.Utilities;
using MiraAPI.Events.Vanilla.Player;
using Il2CppSystem.Runtime.InteropServices;
using MiraAPI.Hud;

namespace DivaniMods.Events.Crewmate.CrewmateInvestigative;

public static class ChameleonEvents
{
    [RegisterEvent]
    public static void CompleteTaskEvent(CompleteTaskEvent @event)
    {
        if (@event.Player.AmOwner && @event.Player.Data.Role is ChameleonRole &&
            OptionGroupSingleton<ChameleonOptions>.Instance.TaskUses)
        {
            var button = CustomButtonSingleton<ChameleonCamouflageButton>.Instance;
            ++button.UsesLeft;
            button.SetUses(button.UsesLeft);
        }
    }
    
}