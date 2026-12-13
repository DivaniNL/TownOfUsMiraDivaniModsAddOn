using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Modules.Bookie;
using DivaniMods.Options.Roles.Impostor.ImpostorSupport;
using DivaniMods.Roles.Impostor.ImpostorSupport;
using DivaniMods.Utilities;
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
    public override float EffectDuration => 7f;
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
        if (player == null || !base.CanUse() || Minigame.Instance ||
            !player.TryGetModifier<BookieUsesModifier>(out var uses) ||
            uses.UsesRemaining <= 0 || !uses.CanSpinThisRound)
        {
            return false;
        }

        return true;
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null || Minigame.Instance ||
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

        var hasSafetyNet = uses.ConsumeSafetyNet();
        DivaniModsPlugin.Instance?.Log.LogInfo("[Bookie] Opening wheel minigame...");
        var slots = BookieWheelSlots.Build();
        int GetRounds(BookieEffect effect) => BookieWheelSlots.IsBuff(effect)
            ? (int)OptionGroupSingleton<BookieOptions>.Instance.PositiveEffectRounds
            : (int)OptionGroupSingleton<BookieOptions>.Instance.NegativeEffectRounds;

        wheel.Open(slots, effect =>
        {
            var rounds = GetRounds(effect);
            DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Callback invoked: effect={effect}, rounds={rounds}");
            if (effect == BookieEffect.SafetyNet)
            {
                uses.GrantSafetyNet();
                return;
            }

            var localPlayer = PlayerControl.LocalPlayer;
            if (localPlayer == null)
            {
                return;
            }

            var existingEffects = localPlayer.GetModifiers<BookieEffectModifier>()
                .Where(existing => existing.Effect == effect).ToArray();

            // Rolling the same effect again in a round makes it stronger.
            if (effect != BookieEffect.BorrowedSupportAbility && existingEffects.Length > 0)
            {
                existingEffects[0].AddStack();
                ShowEffectNotification(effect, rounds);
                return;
            }

            if (effect == BookieEffect.BorrowedSupportAbility)
            {
                // Add a new borrowed support ability (stack) instead of replacing.
                localPlayer.RpcAddModifier<BookieEffectModifier>(
                    (int)effect,
                    (int)BookieSupportAbilities.Random());
                ShowEffectNotification(effect, rounds);
                return;
            }

            // For other effects, replace existing.
            foreach (var existingEffect in existingEffects)
            {
                localPlayer.RpcRemoveModifier(existingEffect.UniqueId);
            }

            if (localPlayer.AddModifier<BookieEffectModifier>(effect) == null)
            {
                DivaniModsPlugin.Instance?.Log.LogError(
                    $"[Bookie] Failed to apply selected effect: {effect}");
            }
            else
            {
                ShowEffectNotification(effect, rounds);
            }
        }, hasSafetyNet);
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

    private void ShowEffectNotification(BookieEffect effect, int rounds)
    {
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] ShowEffectNotification called for {effect}, rounds={rounds}");
        var localeKey = $"DivaniMods.Role.Bookie.Notification.Effect.{effect}";
        var rawText = MiraLocaleManager.Get(localeKey);
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Raw locale text: '{rawText}'");
        var notificationText = rawText.Replace("<rounds>", rounds.ToString());
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Final notification text: '{notificationText}'");

        var notificationIcon = BookieWheelSlots.GetIcon(effect).LoadAsset() ?? DivaniAssets.BookieIcon.LoadAsset();

        Helpers.CreateAndShowNotification(
            $"<b><color=#{ColorUtility.ToHtmlStringRGB(DivaniColors.Bookie)}>{notificationText}</color></b>",
            Color.white,
            new Vector3(0f, 1f, -20f),
            spr: notificationIcon);
        DivaniModsPlugin.Instance?.Log.LogInfo($"[Bookie] Notification created successfully");
    }

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        base.FixedUpdate(playerControl);
    }
}
