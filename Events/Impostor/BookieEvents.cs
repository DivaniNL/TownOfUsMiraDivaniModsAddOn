using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Hud;
using DivaniMods.Buttons.Impostor.ImpostorSupport;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Roles.Impostor.ImpostorSupport;

namespace DivaniMods.Events.Impostor;

public static class BookieEvents
{
    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent evt)
    {
        var killer = evt.Source;
        if (killer == null || !killer.AmOwner || killer.Data?.Role is not BookieRole ||
            !killer.TryGetModifier<BookieUsesModifier>(out var uses))
        {
            return;
        }

        if (uses.AccrueKill())
        {
            CustomButtonSingleton<BookieRollButton>.Instance?.RefreshUses();
        }
    }
}
