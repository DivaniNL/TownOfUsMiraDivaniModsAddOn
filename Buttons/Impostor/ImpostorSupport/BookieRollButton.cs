using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Modules.Bookie;
using DivaniMods.Options.Roles.Impostor.ImpostorSupport;
using DivaniMods.Roles.Impostor.ImpostorSupport;
using TownOfUs.Buttons;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Impostor.ImpostorSupport;

public sealed class BookieRollButton : TownOfUsRoleButton<BookieRole>
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Bookie.Ability.Roll", "Roll");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override ButtonLocation Location => ButtonLocation.BottomRight;
    public override Color TextOutlineColor => DivaniColors.Bookie;
    public override float Cooldown => OptionGroupSingleton<BookieOptions>.Instance.RollCooldown;
    public override int MaxUses => Mathf.Max(1, (int)OptionGroupSingleton<BookieOptions>.Instance.StartingUses);
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.GambleButton;

    public override bool Enabled(RoleBehaviour? role)
    {
        var enabled = role is BookieRole;
        if (enabled && Button != null)
        {
            RefreshUses();
            Button.usesRemainingText.gameObject.SetActive(true);
            Button.usesRemainingSprite.gameObject.SetActive(true);
        }
        return enabled;
    }

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null || !base.CanUse() || Minigame.Instance || player.HasModifier<BookieEffectModifier>() ||
            !player.TryGetModifier<BookieUsesModifier>(out var uses) || uses.UsesRemaining <= 0)
        {
            return false;
        }

        return true;
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null || Minigame.Instance || player.HasModifier<BookieEffectModifier>() ||
            !player.TryGetModifier<BookieUsesModifier>(out var uses) || !uses.TryConsumeUse())
        {
            RefreshUses();
            return;
        }

        RefreshUses();
        var wheel = BookieWheelMinigame.Create();
        if (wheel == null)
        {
            DivaniModsPlugin.Instance?.Log.LogError("[Bookie] Failed to create wheel minigame!");
            uses.RestoreUse();
            RefreshUses();
            return;
        }

        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Opening wheel minigame...");
        wheel.Open(BookieWheelSlots.Build(), effect =>
        {
            DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Effect picked: {effect}");
            PlayerControl.LocalPlayer.AddModifier<BookieEffectModifier>(effect);
        });
    }

    public override void OnEffectEnd()
    {
        base.OnEffectEnd();
        if (Button != null)
        {
            RefreshUses();
            Button.usesRemainingText.gameObject.SetActive(true);
            Button.usesRemainingSprite.gameObject.SetActive(true);
        }
    }

    public void RefreshUses()
    {
        var player = PlayerControl.LocalPlayer;
        if (player != null && player.TryGetModifier<BookieUsesModifier>(out var uses))
        {
            SetUses(uses.UsesRemaining);
        }
    }

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        base.FixedUpdate(playerControl);
    }
}
