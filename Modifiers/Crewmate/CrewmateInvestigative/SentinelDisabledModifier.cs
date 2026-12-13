using MiraAPI.Hud;
using MiraAPI.Modifiers.Types;
using MiraAPI.GameOptions;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Buttons;
using TownOfUs.Modifiers;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;

public sealed class SentinelDisabledModifier : DisabledModifier
{
    private readonly List<GameObject> _hackedIcons = new();

    public override string ModifierName => MiraLocaleManager.Get("DivaniMods.Role.Sentinel.Modifier.Disabled", "Disabled");
    public override float Duration => OptionGroupSingleton<SentinelOptions>.Instance.DisableRoomDuration;
    public override bool AutoStart => false;
    public override bool HideOnUi => true;

    public override void OnActivate()
    {
        base.OnActivate();

        if (!Player.AmOwner || HudManager.Instance == null)
        {
            return;
        }

        var hud = HudManager.Instance;
        AddHackedIcon(hud.ReportButton);
        AddHackedIcon(hud.KillButton);
        AddHackedIcon(hud.ImpostorVentButton);
        AddHackedIcon(hud.UseButton);
        AddHackedIcon(hud.SabotageButton);

        foreach (var button in CustomButtonManager.Buttons)
        {
            if (button is not FakeVentButton && button.Button != null)
            {
                AddHackedIcon(button.Button);
            }
        }

        SetHackActive(true);
    }

    public override void OnDeactivate()
    {
        base.OnDeactivate();
        SetHackActive(false);
        _hackedIcons.Clear();
    }

    private void AddHackedIcon(ActionButton button)
    {
        if (button != null)
        {
            var icon = button.CreateHackedIcon();
            var renderer = icon.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.sprite = DivaniAssets.SentinelDisableOverlay.LoadAsset();
            }

            _hackedIcons.Add(icon);
        }
    }

    private void SetHackActive(bool active)
    {
        foreach (var icon in _hackedIcons)
        {
            if (icon != null)
            {
                icon.SetHackActive(active);
            }
        }
    }
}
