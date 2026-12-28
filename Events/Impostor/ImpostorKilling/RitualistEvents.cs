using MiraAPI.Events;
using MiraAPI.Events.Mira;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Meeting;
using MiraAPI.Events.Vanilla.Player;
using DivaniMods.Buttons.Impostor.ImpostorKilling;
using DivaniMods.Networking.Impostor.ImpostorKilling;
using DivaniMods.Options.Roles.Impostor.ImpostorKilling;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using TownOfUs.Roles;

namespace DivaniMods.Events.Impostor.ImpostorKilling;

public static class RitualistEvents
{
    [RegisterEvent]
    public static void OnAfterMurder(AfterMurderEvent evt)
    {
        if (evt.Source == null || !evt.Source.AmOwner || evt.Source.Data?.Role is not RitualistRole)
        {
            return;
        }

        var ritual = CustomButtonSingleton<RitualistRitualButton>.Instance;
        if (ritual != null)
        {
            ritual.IncreaseUses();
        }
    }
}