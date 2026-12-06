using System.Linq;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using MiraAPI.Translation;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Neutral.NeutralEvil;
using DivaniMods.Roles.Neutral.NeutralEvil;
using DivaniMods.Assets;
using TownOfUs.Buttons;
using UnityEngine;

namespace DivaniMods.Buttons.Neutral.NeutralEvil;

public sealed class InfectButton : TownOfUsTargetButton<PlayerControl>
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.PlagueDoctor.Ability.Infect");
    public override float Cooldown => OptionGroupSingleton<PlagueDoctorOptions>.Instance.InfectCooldown;
    public override float EffectDuration => 0f;
    public override int MaxUses => (int)OptionGroupSingleton<PlagueDoctorOptions>.Instance.MaxInfections;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.PlagueDoctorInfectButton;
    public override float Distance => 1.5f;
    public override ButtonLocation Location { get; set; } = ButtonLocation.BottomRight;
    public override Color TextOutlineColor => PlagueDoctorRole.PlagueDoctorColor;
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;

    public override bool Enabled(RoleBehaviour? role)
    {
        return role is PlagueDoctorRole;
    }

    public override PlayerControl? GetTarget()
    {
        var localPlayer = PlayerControl.LocalPlayer;
        if (localPlayer == null) return null;

        var plagueDoctor = localPlayer.Data?.Role as PlagueDoctorRole;
        if (plagueDoctor == null) return null;

        var closest = localPlayer.GetClosestPlayer(true, Distance, true);

        if (closest != null && PlagueDoctorRole.IsInfected(closest))
        {
            return null;
        }

        return closest;
    }

    public override void SetOutline(bool active)
    {
        if (Target == null) return;
        Target.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(PlagueDoctorRole.PlagueDoctorColor));
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        if (target == null || target.Data == null || target.Data.IsDead || target.Data.Disconnected ||
            target == PlayerControl.LocalPlayer)
        {
            return false;
        }

        return target.Data.Role is not PlagueDoctorRole && !PlagueDoctorRole.IsInfected(target);
    }

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        if (player?.Data?.Role is not PlagueDoctorRole || player.Data.IsDead ||
            PlagueDoctorRole.NumInfectionsRemaining <= 0)
        {
            return false;
        }

        SetUses(PlagueDoctorRole.NumInfectionsRemaining);
        return base.CanUse();
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        var target = Target;
        if (player?.Data?.Role is not PlagueDoctorRole || player.Data.IsDead || target == null ||
            !IsTargetValid(target) || PlagueDoctorRole.NumInfectionsRemaining <= 0)
        {
            return;
        }

        PlagueDoctorRole.InfectPlayer(target);
        PlagueDoctorRole.NumInfectionsRemaining--;
        PlayInfectSound();
        ResetTarget();
    }

    private static void PlayInfectSound()
    {
        if (!SoundManager.Instance)
        {
            return;
        }

        var clip = DivaniAssets.InfectSound.LoadAsset();
        if (clip != null)
        {
            SoundManager.Instance.PlaySound(clip, false, 1f);
        }
    }
}