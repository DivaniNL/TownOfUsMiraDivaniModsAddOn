using MiraAPI.Modifiers;
using TownOfUs.Roles;

namespace DivaniMods.Modifiers.Impostor;

public sealed class BookieUsesModifier : BaseModifier
{
    private int _killsTowardNextUse;

    public override string ModifierName => "Bookie Uses";
    public override bool HideOnUi => true;

    public int UsesRemaining { get; private set; }

    public override void OnActivate()
    {
        if (Player.AmOwner)
        {
            UsesRemaining = (int)OptionGroupSingleton<BookieOptions>.Instance.StartingUses;
            _killsTowardNextUse = 0;
        }
    }

    public bool TryConsumeUse()
    {
        if (!Player.AmOwner || UsesRemaining <= 0)
        {
            return false;
        }

        UsesRemaining--;
        return true;
    }

    public void RestoreUse()
    {
        if (Player.AmOwner)
        {
            UsesRemaining++;
        }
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