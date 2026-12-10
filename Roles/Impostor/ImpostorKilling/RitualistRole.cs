using HarmonyLib;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Networking;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using TownOfUs;
using TownOfUs.Assets;
using TownOfUs.Extensions;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Modules;
using TownOfUs.Modules.Components;
using TownOfUs.Modules.Wiki;
using TownOfUs.Networking;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;
using UnityEngine;
using DivaniMods.Assets;
using DivaniMods.Buttons.Impostor.ImpostorKilling;
using DivaniMods.Interfaces;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Options.Roles.Impostor.ImpostorKilling;

namespace DivaniMods.Roles.Impostor.ImpostorKilling;

#pragma warning disable CA1001 // Types that own disposable fields should be disposable
public sealed class RitualistRole(IntPtr cppPtr) : ImpostorRole(cppPtr), IDivaniRole, IWikiDiscoverable, IDoomable
#pragma warning restore CA1001 // Types that own disposable fields should be disposable
{
    private MeetingMenu? eliminateMenu;

    public DoomableType DoomHintType => DoomableType.Fearmonger;
    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Ritualist", "Ritualist");
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Ritualist.MedDescription");
    public string RoleLongDescription => MiraLocaleManager.Get("DivaniMods.Role.Ritualist.LongDescription");

    public string GetAdvancedDescription() =>
        MiraLocaleManager.Get("DivaniMods.Role.Ritualist.AdvancedDescription") +
        MiscUtils.AppendOptionsText(GetType());

    public Color RoleColor => TownOfUsColors.Impostor;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;
    public RoleAlignment RoleAlignment => RoleAlignment.ImpostorKilling;

    public float StrikesLeft { get; set; }

    public int IncorrectRituals { get; set; }
    public int CorrectRituals { get; set; }

    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(DivaniAssets.RitualistIcon.LoadAsset(), "DivaniMod.Role.Impostor.Ritualist", 1.45f),
        OptionsScreenshot = DivaniAssets.RitualistBanner,
        Icon = DivaniAssets.RitualistIcon
    };

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities
    {
        get
        {
            return
            [
                new(MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Ability.Ritual"),
                    MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Ability.Ritual.Description"),
                    DivaniAssets.RitualistRitual),
                new(MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Ability.Eliminate"),
                    MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Ability.Eliminate.Description"),
                    DivaniAssets.RitualistEliminate),
            ];
        }
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        StrikesLeft = OptionGroupSingleton<RitualistOptions>.Instance.MaxEliminations.Value;
        IncorrectRituals = 0;
        CorrectRituals = 0;
        
        
        eliminateMenu = new MeetingMenu(
                this,
                CheckElimination,
                MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Ability.Eliminate"),
                MeetingAbilityType.Click,
                DivaniAssets.RitualistEliminate,
                null!,
                IsExempt,
                position: new Vector3(-0.35f, 0f, -3f));
    }

    public override void OnMeetingStart()
    {
        RoleBehaviourStubs.OnMeetingStart(this);

        var meeting = MeetingHud.Instance;
        if (Player.AmOwner && meeting != null && !Player.HasDied())
        {
            eliminateMenu?.GenButtons(meeting, true);
        }
    }

    [HideFromIl2Cpp]
    public bool IsExempt(PlayerVoteArea voteArea)
    {
        if (StrikesLeft <= 0)
        {
            return true;
        }

        if (Player.HasModifier<JailedModifier>())
        {
            return true;
        }

        if (voteArea == null || voteArea.PlayerId == Player.PlayerId)
        {
            return true;
        }

        var votePlayer = voteArea.GetPlayer();

        if (votePlayer == null || votePlayer.HasDied())
        {
            return true;
        }

        if (votePlayer.HasModifier<RitualistRitualizedModifier>())
        {
            return false;
        }

        return true;
    }

    [HideFromIl2Cpp]
    public static void CheckElimination(PlayerVoteArea voteArea, MeetingHud meeting)
    {
        var ritualist = PlayerControl.LocalPlayer;
        var ritualistRole = ritualist.GetRole<RitualistRole>();
        if (ritualistRole == null) return;

        if (ritualistRole.StrikesLeft <= 0) return;
        
        if (voteArea == null) return;

        var player = voteArea.GetPlayer();

        if (player == null) return;

        if (meeting.state == MeetingHud.MeetingStates.Discussion) return;

        if (ritualistRole.IsExempt(voteArea)) return;

        if (!player.HasModifier<RitualistRitualizedModifier>()) return;

        MeetingMenu.Instances.Do(x => x.HideSingle(player.PlayerId));

        if (player.TryGetModifier<OracleBlessedModifier>(out var oracleMod))
        {
            OracleRole.RpcOracleBlessNotify(PlayerControl.LocalPlayer, oracleMod.Oracle, player);
            return;
        }

        ritualistRole.StrikesLeft--;
        

        RpcRitualistEliminate(PlayerControl.LocalPlayer, player);

        ritualistRole.eliminateMenu?.GenButtons(meeting, true);
    }

    [MethodRpc((uint)DivaniRpcCalls.RitualistEliminate)]
    public static void RpcRitualistEliminate(PlayerControl ritualist, PlayerControl victim)
    {

        Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.ImpSoft));
        TouAudio.PlaySound(DivaniAssets.RitualistRit);

        var notif1 = Helpers.CreateAndShowNotification(
            $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Notification.Elimination")
            .Replace("<player>", victim.Data.PlayerName)}</b>",
            Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.RitualistIcon.LoadAsset());

        notif1.AdjustNotification();

        if (PlayerControl.LocalPlayer == ritualist)
        {
            ritualist.RpcMeetingMurder(victim,MeetingAnimation.PlayerNameplateAnimation, CustomTouMurderRpcs.GetRandomMeetingAnim(DeathAnimType.Nameplate),
                causeOfDeath: "RitualistRitualized");
        }

    }

    public void OpenPlayerMenu()
    {
        var playerMenu = CustomPlayerMenu.Create();

        playerMenu.Begin(
            plr => !plr.HasDied() && !plr.HasModifier<RitualistRitualizedModifier>() && !plr.AmOwner,
            plr =>
            {
                playerMenu.ForceClose();

                if (plr != null)
                {
                    OpenRoleMenu(plr);
                }
            });
    }

    [HideFromIl2Cpp]
    public void OpenRoleMenu(PlayerControl player)
    {
        var playerMenu = GuesserMenu.Create();
        playerMenu.Begin(IsRoleValid, ClickRoleHandle);

        [HideFromIl2Cpp]
        void ClickRoleHandle(RoleBehaviour role)
        {
            playerMenu.Close();
            CustomButtonSingleton<RitualistRitualButton>.Instance.MenuOpen = false;

            if (player.Data.Role.Role == role.Role)
            {
                Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Doomsayer));
                TouAudio.PlaySound(DivaniAssets.RitualistRit);

                var notif1 = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Notification.RitualSuccess")
                    .Replace("<player>", player.Data.PlayerName)}</b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.RitualistIcon.LoadAsset());

                notif1.AdjustNotification();

                RpcRitualistRitualize(PlayerControl.LocalPlayer, player, RoleId.Get(role.GetType()));
            }
            else
            {
                Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Impostor));

                var notif1 = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Notification.RitualFail")
                    .Replace("<player>", player.Data.PlayerName)
                    .Replace("<role>", role.GetRoleName())}</b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.RitualistIcon.LoadAsset());

                notif1.AdjustNotification();

                var notif2 = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Notification.BloodSlows")}</b>",
                    Color.red, new Vector3(0f, 1f, -20f), spr: DivaniAssets.RitualistIcon.LoadAsset());

                notif2.AdjustNotification();
                IncorrectRituals++;


            }

            CustomButtonSingleton<RitualistRitualButton>.Instance.ResetCooldownAndOrEffect();
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.RitualistRitualize)]
    public static void RpcRitualistRitualize(PlayerControl ritualist, PlayerControl victim, ushort victimRoleId)
    {
        victim.AddModifier<RitualistRitualizedModifier>(victimRoleId);

        if ((RitualistRitualDeathType)OptionGroupSingleton<RitualistOptions>.Instance.DeathType.Value == RitualistRitualDeathType.DuringRound)
                {
                    var notif1 = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Ritualist.Notification.Elimination")
                    .Replace("<player>", victim.Data.PlayerName)}</b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.RitualistIcon.LoadAsset());

                    if (!PlayerControl.LocalPlayer.IsHost())
                    {
                        return;
                    }



                    ritualist.RpcSpecialMurder(victim, MeetingCheck.OutsideMeeting, true, true, resetKillTimer: false, teleportMurderer: false, causeOfDeath: "RitualistRitualized");
                }
    }


    private bool IsRoleValid(RoleBehaviour role)
    {
        if (role.IsDead || role is IGhostRole)
        {
            return false;
        }

        if (role.IsImpostor())
        {
            return false;
        }

        if (role.GetRoleAlignment() == RoleAlignment.CrewmateInvestigative)
        {
            return OptionGroupSingleton<RitualistOptions>.Instance.EliminateCI.Value;
        }

        if (role is MayorRole)
        {
            return true;
        }

        if (role.GetRoleAlignment() is RoleAlignment.CrewmateInvestigative || role.GetRoleAlignment() is RoleAlignment.CrewmateKilling || role.GetRoleAlignment() is RoleAlignment.CrewmatePower || role.GetRoleAlignment() is RoleAlignment.CrewmateProtective || role.GetRoleAlignment() is RoleAlignment.CrewmateSupport || role.GetRoleAlignment() is RoleAlignment.NeutralBenign || role.GetRoleAlignment() is RoleAlignment.NeutralEvil || role.GetRoleAlignment() is RoleAlignment.NeutralKilling || role.GetRoleAlignment() is RoleAlignment.NeutralOutlier)
        {
            return true;
        }

        return false;
    }
}