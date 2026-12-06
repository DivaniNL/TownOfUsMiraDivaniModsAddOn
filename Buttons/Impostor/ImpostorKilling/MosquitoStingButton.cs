using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using MiraAPI.Translation;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Game.Alliance;
using DivaniMods.Networking.Impostor.ImpostorKilling;
using DivaniMods.Options.Roles.Impostor.ImpostorKilling;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using TownOfUs.Buttons;
using TownOfUs.Modules.Components;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Impostor.ImpostorKilling;

public sealed class MosquitoStingButton : TownOfUsButton, IDiseaseableButton
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Mosquito.Ability.Sting");
    public override float Cooldown => OptionGroupSingleton<MosquitoOptions>.Instance.StingCooldown;
    public override float EffectDuration => 0f;
    public override int MaxUses => (int)OptionGroupSingleton<MosquitoOptions>.Instance.StingCharges;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.MosquitoStingButton;
    public override ButtonLocation Location => ButtonLocation.BottomRight;
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;

    public static MosquitoStingButton? Instance { get; private set; }
    public static int ChargesPerKill => (int)OptionGroupSingleton<MosquitoOptions>.Instance.ChargesPerKill;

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
        return role is MosquitoRole;
    }

    public void SetDiseasedTimer(float multiplier)
    {
        SetTimer(Cooldown * multiplier);
    }

    private static MosquitoTargetMode Mode =>
        (MosquitoTargetMode)OptionGroupSingleton<MosquitoOptions>.Instance.TargetMode.Value;

    private static bool IsValidTarget(PlayerControl? target, PlayerControl player) =>
        target?.Data is { Disconnected: false, IsDead: false } &&
        target.PlayerId != player.PlayerId &&
        (!target.IsImpostorAligned() || BetrayerRevealedModifier.AllowsImpostorTarget(player, target));

    private static PlayerControl? GetFarthestTarget(PlayerControl player)
    {
        PlayerControl? farthest = null;
        var maxDistance = -1f;
        var playerPosition = player.GetTruePosition();

        foreach (var candidate in PlayerControl.AllPlayerControls)
        {
            if (!IsValidTarget(candidate, player))
            {
                continue;
            }

            var distance = Vector2.Distance(playerPosition, candidate.GetTruePosition());
            if (distance > maxDistance)
            {
                farthest = candidate;
                maxDistance = distance;
            }
        }

        return farthest;
    }

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        return player?.Data is { IsDead: false } &&
               base.CanUse() &&
               GetFarthestTarget(player) != null &&
               Timer <= 0f;
    }

    public override void ClickHandler()
    {
        if (!CanUse())
        {
            return;
        }

        var player = PlayerControl.LocalPlayer;
        if (player == null || player.HasModifier<GlitchHackedModifier>())
        {
            return;
        }

        if (Mode == MosquitoTargetMode.PlayerSelection)
        {
            if (Minigame.Instance != null)
            {
                return;
            }

            OpenTargetMenu(player);
            return;
        }

        OnClick();
        Timer = Cooldown;
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        var target = player == null ? null : GetFarthestTarget(player);
        if (player != null && target != null)
        {
            FireAndConsume(player, target);
        }
    }

    public void AddCharges(int amount)
    {
        if (amount > 0)
        {
            ApplyUses(UsesLeft + amount);
        }
    }

    public void ResetCharges() => ApplyUses(MaxUses);

    private void FireAndConsume(PlayerControl shooter, PlayerControl target)
    {
        Fire(shooter, target);
        if (UsesLeft > 0)
        {
            ApplyUses(UsesLeft - 1);
        }
    }

    private static void Fire(PlayerControl shooter, PlayerControl target)
    {
        var aimbotMode = OptionGroupSingleton<MosquitoOptions>.Instance.AimbotMode;
        var destination = target.GetTruePosition();
        MosquitoRpc.RpcSpawnMosquito(shooter, target.PlayerId, destination.x, destination.y, aimbotMode);

        var killButton = CustomButtonSingleton<MosquitoKillButton>.Instance;
        if (killButton != null)
        {
            killButton.SetTimer(killButton.Cooldown);
        }

        shooter.SetKillTimer(killButton?.Cooldown ?? shooter.GetKillCooldown());
    }

    private void OpenTargetMenu(PlayerControl player)
    {
        var menu = CustomPlayerMenu.Create();
        menu.transform.FindChild("PhoneUI").GetChild(0).GetComponent<SpriteRenderer>().material =
            player.cosmetics.currentBodySprite.BodySprite.material;
        menu.transform.FindChild("PhoneUI").GetChild(1).GetComponent<SpriteRenderer>().material =
            player.cosmetics.currentBodySprite.BodySprite.material;

        menu.Begin(
            target => IsValidTarget(target, player),
            target =>
            {
                menu.ForceClose();
                if (target == null || !IsValidTarget(target, player))
                {
                    return;
                }

                FireAndConsume(player, target);
                Timer = Cooldown;
            });
    }
}