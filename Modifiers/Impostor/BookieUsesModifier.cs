using MiraAPI.Modifiers;
using TownOfUs.Roles;

namespace DivaniMods.Modifiers.Impostor;

public sealed class BookieUsesModifier : BaseModifier
{
    private int _killsTowardNextUse;

    public override string ModifierName => "Bookie Uses";
    public override bool HideOnUi => true;

    public int UsesRemaining { get; private set; }
    public bool HasSafetyNet { get; private set; }
    public bool RolledSafetyNetThisRound { get; private set; }
    public int SpinsThisRound { get; private set; }
    public bool CanSpinThisRound
    {
        get
        {
            var maxSpins = Math.Max(1, (int)OptionGroupSingleton<BookieOptions>.Instance.MaxSpinsPerRound);
            return SpinsThisRound < maxSpins;
        }
    }

    public override void OnActivate()
    {
        if (Player.AmOwner)
        {
            UsesRemaining = (int)OptionGroupSingleton<BookieOptions>.Instance.StartingUses;
            _killsTowardNextUse = 0;
            SpinsThisRound = 0;
            HasSafetyNet = false;
            RolledSafetyNetThisRound = false;
        }
    }

    public override void OnMeetingStart()
    {
        if (Player.AmOwner)
        {
            SpinsThisRound = 0;
            RolledSafetyNetThisRound = false;
        }
    }

    public bool TryConsumeUse()
    {
        if (!Player.AmOwner || UsesRemaining <= 0 || !CanSpinThisRound)
        {
            return false;
        }

        UsesRemaining--;
        SpinsThisRound++;
        return true;
    }

    public void RestoreUse()
    {
        if (Player.AmOwner)
        {
            UsesRemaining++;
            if (SpinsThisRound > 0)
            {
                SpinsThisRound--;
            }
        }
    }

    public void GrantSafetyNet()
    {
        if (Player.AmOwner)
        {
            HasSafetyNet = true;
            RolledSafetyNetThisRound = true;
        }
    }

    public bool ConsumeSafetyNet()
    {
        if (!Player.AmOwner || !HasSafetyNet)
        {
            return false;
        }

        HasSafetyNet = false;
        return true;
    }

    public bool AccrueKill()
    {
        if (!Player.AmOwner)
        {
            return false;
        }

        var killsPerUse = (int)OptionGroupSingleton<BookieOptions>.Instance.KillsPerExtraUse;
        if (killsPerUse <= 0)
        {
            return false;
        }

        _killsTowardNextUse++;
        if (_killsTowardNextUse < killsPerUse)
        {
            return false;
        }

        _killsTowardNextUse = 0;
        UsesRemaining++;
        return true;
    }
}