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
using System.Text;
using Reactor.Utilities.Extensions;

namespace DivaniMods.Roles.Impostor.ImpostorKilling;

public sealed class RitualistRole(IntPtr cppPtr) : ImpostorRole(cppPtr), IDivaniRole, IWikiDiscoverable, IDoomable
{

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

    public Dictionary<PlayerControl, RoleBehaviour> RitualVictims = new();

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
            ];
        }
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
    }

    public override void OnMeetingStart()
    {
        RoleBehaviourStubs.OnMeetingStart(this);
        if (RitualVictims.Any())
        {
            GenerateReport();
        }
    }

    /*[MethodRpc((uint)DivaniRpcCalls.RitualistEliminate)]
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

    }*/

    [MethodRpc((uint)DivaniRpcCalls.RitualistRitualize)]
    public static void RpcRitualistRitualize(PlayerControl ritualist, PlayerControl victim, ushort victimRoleId)
    {
        victim.AddModifier<RitualistRitualizedModifier>(victimRoleId);

        if (!PlayerControl.LocalPlayer.IsHost())
        {
            return;
        }

        ritualist.RpcSpecialMurder(victim, MeetingCheck.Ignore, true, true, resetKillTimer: false, teleportMurderer: false, causeOfDeath: "RitualistRitualized");
    }

    private void GenerateReport()
    {
        var reportBuilder = new StringBuilder();

        if (!Player)
        {
            return;
        }

        if (!RitualVictims.Any())
        {
            return;
        }

        foreach (var (player, role) in RitualVictims)
        {
            reportBuilder.AppendLine(
                MiraLocaleManager.Get("The Ritualist struck down <player>, the <role>")
                .Replace("<player>", player.Data.PlayerName)
                .Replace("<role>", role.GetRoleName()));
        }

        var report = reportBuilder.ToString();

        if (HudManager.Instance && report.Length > 0)
        {
            var title =
                $"<color=#{TownOfUsColors.ImpSoft.ToHtmlStringRGBA()}>Ritualist Deaths</color>";
            MiscUtils.CreateFakedChatWithSprite(DivaniAssets.RitualistPlayerSprite, PlayerControl.LocalPlayer.Data,
                title, report, false, true, true, -0.05f);
        }
    }


    public bool IsRoleValid(RoleBehaviour role)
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