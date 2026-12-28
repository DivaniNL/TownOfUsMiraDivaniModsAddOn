using DivaniMods.Modules.Monster;
using DivaniMods.Roles.Neutral.NeutralKilling;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Events.Vanilla.Player;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Game.Assailant;
using TownOfUs.Modules;

namespace DivaniMods.Events.Neutral.NeutralKilling;

public static class MonsterEvents
{
    [RegisterEvent]
    public static void OnPlayerDeath(PlayerDeathEvent @event)
    {
        var player = @event.Player;
        if (player != null) MonsterState.ReleaseOnOtherDeath(player.PlayerId);
    }

    [RegisterEvent(100)]
    public static void AfterMurderHandler(AfterMurderEvent @event)
    {
        var source = @event.Source;
        var target = @event.Target;
        if (source == null || source.Data?.Role is not MonsterRole)
        {
            return;
        }

        if (!GameHistory.PlayerStats.TryGetValue(source.PlayerId, out var stats))
        {
            return;
        }

        var isDigestionKill = MonsterState.IsDigesting ||
                              (target != null && (MonsterState.WasDigestedVictim(target.PlayerId) ||
                                                  MonsterState.IsEaten(target.PlayerId)));

        if (isDigestionKill)
        {
            if (target != null)
            {
                MonsterState.ConsumeDigestedVictim(target.PlayerId);
                target.Visible = true;
                target.moveable = true;
                var collider = target.GetComponent<UnityEngine.Collider2D>();
                if (collider != null) collider.enabled = true;
            }

            if (MeetingHud.Instance && source.HasModifier<AssassinModifier>())
            {
                if (source != target)
                {
                    stats.CorrectAssassinKills = Math.Max(0, stats.CorrectAssassinKills - 1);
                }
                else
                {
                    stats.IncorrectAssassinKills = Math.Max(0, stats.IncorrectAssassinKills - 1);
                }
            }
            return;
        }

        // Meeting murder that is NOT digestion: Monster guessed via Assassin!
        if (MeetingHud.Instance && source.HasModifier<AssassinModifier>())
        {
            // Guesses count as guesses (CorrectAssassinKills / IncorrectAssassinKills incremented by TownOfUs).
            // Undo the default regular kill count so guesses don't also count as regular kills towards stats:
            if (source != target)
            {
                stats.CorrectKills = Math.Max(0, stats.CorrectKills - 1);
            }
            else
            {
                stats.IncorrectKills = Math.Max(0, stats.IncorrectKills - 1);
            }
        }
    }
}