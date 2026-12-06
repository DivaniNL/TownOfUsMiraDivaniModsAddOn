using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Modules.Watcher;
using DivaniMods.Networking.Neutral.NeutralKilling;
using DivaniMods.Options.Roles.Neutral.NeutralKilling;
using DivaniMods.Roles.Neutral.NeutralKilling;
using TownOfUs.Buttons;
using UnityEngine;

namespace DivaniMods.Buttons.Neutral.NeutralKilling;

public sealed class WatcherWatchButton : TownOfUsButton, IDiseaseableButton
{
    public static WatcherWatchButton? Instance { get; private set; }

    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Watcher.Ability.Watch");
    public override float Cooldown => OptionGroupSingleton<WatcherOptions>.Instance.WatchCooldown;
    public override float EffectDuration => 0f;
    public override int MaxUses => (int)OptionGroupSingleton<WatcherOptions>.Instance.InitialWatchCharges;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.WatcherWatchButton;
    public override ButtonLocation Location => ButtonLocation.BottomRight;
    public override Color TextOutlineColor => WatcherRole.WatcherColor;
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;

    private int _killsTowardCharge;

    public int KillsTowardCharge => _killsTowardCharge;

    public int CurrentCharges => UsesLeft;

    private void ApplyUses(int amount)
    {
        if (Button == null)
        {
            UsesLeft = Mathf.Max(0, amount);
            return;
        }

        SetUses(amount);
        Button.usesRemainingText.gameObject.SetActive(true);
        Button.usesRemainingSprite.gameObject.SetActive(true);
    }

    public override bool Enabled(RoleBehaviour? role)
    {
        Instance = this;
        return role is WatcherRole;
    }

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    public void AddCharges(int amount)
    {
        if (amount != 0)
        {
            ApplyUses(UsesLeft + amount);
        }
    }

    public void ResetCharges()
    {
        _killsTowardCharge = 0;
        ApplyUses(MaxUses);
    }

    public void AccrueKill()
    {
        var killsPerCharge = (int)OptionGroupSingleton<WatcherOptions>.Instance.KillsPerExtraCharge;
        if (killsPerCharge <= 0)
        {
            return;
        }

        _killsTowardCharge++;
        if (_killsTowardCharge >= killsPerCharge)
        {
            _killsTowardCharge = 0;
            AddCharges(1);
        }
    }

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        return player?.Data is { IsDead: false } &&
               !WatcherLightSystem.IsActive &&
               base.CanUse() &&
               Timer <= 0f;
    }

    public override void ClickHandler()
    {
        if (!CanUse())
        {
            return;
        }

        OnClick();
        if (UsesLeft > 0)
        {
            ApplyUses(UsesLeft - 1);
        }
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return;
        }

        var options = OptionGroupSingleton<WatcherOptions>.Instance;
        var greenDuration = UnityEngine.Random.Range(
            Mathf.Min(options.GreenLightMinDuration, options.GreenLightMaxDuration),
            Mathf.Max(options.GreenLightMinDuration, options.GreenLightMaxDuration));
        var loops = Mathf.Max(1, (int)options.RedLightGreenLightLoops);
        WatcherRpc.RpcStartLights(
            player,
            greenDuration,
            options.RedLightDuration,
            options.RedLightGracePeriod,
            loops);
    }
}