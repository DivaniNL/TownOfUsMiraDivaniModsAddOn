using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Keybinds;
using MiraAPI.Utilities.Assets;
using TownOfUs;
using TownOfUs.Buttons;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;
using UnityEngine;
using DivaniMods.Assets;
using DivaniMods.Options.Roles.Impostor.ImpostorKilling;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using MiraAPI.Translation;
using DivaniMods.Modifiers.Impostor;
using TownOfUs.Modules.Components;
using Il2CppInterop.Runtime.Attributes;
using TownOfUs.Assets;

namespace DivaniMods.Buttons.Impostor.ImpostorKilling;

public sealed class RitualistRitualButton : TownOfUsRoleButton<RitualistRole>
{
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Ability.Ritual");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override float Cooldown =>
        OptionGroupSingleton<RitualistOptions>.Instance?.RitualCooldown?.Value ?? 25f;
    public override int MaxUses =>
        (int)(OptionGroupSingleton<RitualistOptions>.Instance?.RitualUses?.Value ?? 3f);
    public override float EffectDuration =>
        OptionGroupSingleton<RitualistOptions>.Instance?.RitualDelay?.Value ?? 2.5f;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.RitualistRitual;
    public override ButtonLocation Location => ButtonLocation.BottomRight;
    public override bool ShouldPauseInVent => true;
    public PlayerControl? victim { get; set; }
    public RoleBehaviour? victimRole { get; set; }

    public override bool CanUse()
    {
        return base.CanUse() && !EffectActive && Timer <= 0;
    }

    public override void ClickHandler()
    {
        if (!CanUse())
        {
            return;
        }

        OnClick();
    }

    protected override void OnClick()
    {
        var playerMenu = CustomPlayerMenu.Create();

        playerMenu.Begin(
            plr => !plr.HasDied() && !plr.HasModifier<RitualistRitualizedModifier>() && !plr.AmOwner,
            plr =>
            {
                playerMenu.ForceClose();

                if (plr != null)
                {
                    var playerMenu = GuesserMenu.Create();
                    playerMenu.Begin(Role.IsRoleValid, ClickRoleHandle);

                    [HideFromIl2Cpp]
                    void ClickRoleHandle(RoleBehaviour role)
                    {
                        playerMenu.Close();

                        if (plr.Data.Role.Role == role.Role)
                        {
                            Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Doomsayer));
                            TouAudio.PlaySound(DivaniAssets.RitualistRit);

                            var notif1 = Helpers.CreateAndShowNotification(
                                $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Notification.RitualSuccess")
                                .Replace("<player>", plr.Data.PlayerName)}</b>",
                                Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.RitualistIcon.LoadAsset());

                            notif1.AdjustNotification();

                            EffectActive = true;

                            victim = plr;
                            victimRole = role;

                            Role.RitualVictims.Add(plr, role);
                        }
                        else
                        {
                            Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Impostor));

                            var notif1 = Helpers.CreateAndShowNotification(
                                $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Notification.RitualFail")
                                .Replace("<player>", plr.Data.PlayerName)
                                .Replace("<role>", role.GetRoleName())}</b>",
                                Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.RitualistIcon.LoadAsset());

                            notif1.AdjustNotification();

                        }

                        DecreaseUses();
                        ResetCooldownAndOrEffect();
                    }
                }
                else
                {
                    EffectActive = false;
                    Timer = 0.01f;
                }
            });
    }

    public override void OnEffectEnd()
    {
        base.OnEffectEnd();

        if (victim != null && victimRole != null)
        {
            RitualistRole.RpcRitualistRitualize(PlayerControl.LocalPlayer, victim, RoleId.Get(victimRole.GetType()));
        }
        victim = null;
        victimRole = null;
    }
}