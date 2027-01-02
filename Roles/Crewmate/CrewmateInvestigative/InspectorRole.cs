using AmongUs.GameOptions;
using System.Linq;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using MiraAPI.Utilities.Assets;
using Reactor.Networking.Attributes;
using Reactor.Utilities;
using DivaniMods.Assets;
using DivaniMods.Interfaces;
using DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;
using DivaniMods.Modules.Monster;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;
using TownOfUs.Buttons;
using TownOfUs.Extensions;
using TownOfUs.Assets;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Modifiers.Game;
using TownOfUs.Modules;
using TownOfUs.Modules.Components;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Roles.Crewmate.CrewmateInvestigative;

#pragma warning disable CA1001 // Types that own disposable fields should be disposable
public sealed class InspectorRole(IntPtr cppPtr) : CrewmateRole(cppPtr), IDivaniRole, IWikiDiscoverable, IDoomable
#pragma warning restore CA1001 // Types that own disposable fields should be disposable
{
    private MeetingMenu? inspectMenu;
    private MeetingMenu? publishMenu;
    private MeetingMenu? forgeMenu;
    private GuesserMenu? inspectGuesserMenu;

    public Color RoleColor => DivaniColors.Inspector;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateInvestigative;

    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Inspector", "Inspector");
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Inspector.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Inspector.MedDescription");
    public string RoleLongDescription => MiraLocaleManager.Get("DivaniMods.Role.Inspector.LongDescription");

    public DoomableType DoomHintType => DoomableType.Insight;

    public static Dictionary<PlayerControl, RoleBehaviour> InspectedPlayers { get; } = [];
    public int playersPublished { get; set; }
    public int RoundInspects { get; set; }
    private bool InspectLockedThisMeeting;

    public string GetAdvancedDescription() =>
        MiraLocaleManager.Get("DivaniMods.Role.Inspector.AdvancedDescription") +
        MiscUtils.AppendOptionsText(GetType());

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities
    {
        get
        {
            return
            [
                new(MiraLocaleManager.Get("DivaniMods.Role.Inspector.Ability.Inspect"),
                    MiraLocaleManager.Get("DivaniMods.Role.Inspector.Ability.Inspect.Description"),
                    DivaniAssets.InspectorInspect),
                new(MiraLocaleManager.Get("DivaniMods.Role.Inspector.Ability.Publish"),
                    MiraLocaleManager.Get("DivaniMods.Role.Inspector.Ability.Publish.Description"),
                    DivaniAssets.InspectorPublishButton),
                new(MiraLocaleManager.Get("DivaniMods.Role.Inspector.Ability.Forge"),
                    MiraLocaleManager.Get("DivaniMods.Role.Inspector.Ability.Forge.Description"),
                    DivaniAssets.InspectorForgeButton)
            ];
        }
    }

    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(DivaniAssets.InspectorIcon.LoadAsset(), "DivaniMod.Role.Crewmate.Inspector", 1.45f),
        Icon = DivaniAssets.InspectorIcon,
        IntroSound = TouAudio.GlitchSound,
        MaxRoleCount = 1,
        OptionsScreenshot = DivaniAssets.InspectorBanner
    };

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        InspectedPlayers.Clear();
        RoundInspects = 0;
        playersPublished = 0;
        InspectLockedThisMeeting = false;

        inspectMenu = new MeetingMenu(
                this,
                OpenInspectMenu,
                MeetingAbilityType.Click,
                DivaniAssets.InspectorInspect,
                null!,
                IsInspectExempt,
                hoverColor: RoleColor);
        
        publishMenu = new MeetingMenu(
                this,
                CheckPublish,
                MiraLocaleManager.Get("DivaniMods.Role.Inspector.Ability.Publish"),
                MeetingAbilityType.Click,
                DivaniAssets.InspectorPublishButton,
                null!,
                IsPublishExempt,
                position: new Vector3(-0.35f, 0f, -3f));
        
        forgeMenu = new MeetingMenu(
                this,
                OpenForgeMenu,
                MiraLocaleManager.Get("DivaniMods.Role.Inspector.Ability.Forge"),
                MeetingAbilityType.Click,
                DivaniAssets.InspectorForgeButton,
                null!,
                IsForgeExempt,
                position: new Vector3(1f, 0f, -3f));
    }
    public override void OnMeetingStart()
    {
        RoleBehaviourStubs.OnMeetingStart(this);

        foreach (var uninspectable in ModifierUtils.GetPlayersWithModifier<InspectorUninspectableModifier>().ToList())
        {
            uninspectable.RemoveModifier<InspectorUninspectableModifier>();
        }

        RoundInspects = 0;
        InspectLockedThisMeeting = false;
        var meeting = MeetingHud.Instance;
        if (Player.AmOwner && meeting != null && !IsInspectorUnavailable())
        {
            inspectMenu?.GenButtons(meeting, true);
            publishMenu?.GenButtons(meeting, true);
            forgeMenu?.GenButtons(meeting, true);
        }

        RefreshButtons();
    }

    [HideFromIl2Cpp]
    private bool IsInspectorUnavailable()
    {
        return Player == null || Player.HasDied() ||
               MonsterState.IsEaten(Player.PlayerId) ||
               MonsterState.WasDigestedVictim(Player.PlayerId);
    }

    [HideFromIl2Cpp]
    public void OpenInspectMenu(PlayerVoteArea voteArea, MeetingHud meeting)
    {
        if (meeting.state == MeetingHud.MeetingStates.Discussion || IsInspectExempt(voteArea))
        {
            return;
        }

        if (Minigame.Instance)
        {
            return;
        }

        var inspectTarget = GameData.Instance.GetPlayerById(voteArea.PlayerId)?.Object;
        if (inspectTarget == null)
        {
            return;
        }

        inspectGuesserMenu = GuesserMenu.Create();
        inspectGuesserMenu.Begin(IsRoleValid, role => OnRoleSelected(role, inspectTarget.PlayerId));
    }

    [HideFromIl2Cpp]
    public void OpenForgeMenu(PlayerVoteArea voteArea, MeetingHud meeting)
    {

        if (meeting.state == MeetingHud.MeetingStates.Discussion || IsForgeExempt(voteArea))
        {
            return;
        }

        if (Minigame.Instance)
        {
            return;
        }

        var forgeTarget = GameData.Instance.GetPlayerById(voteArea.PlayerId)?.Object;
        if (forgeTarget == null)
        {
            return;
        }

        inspectGuesserMenu = GuesserMenu.Create();
        inspectGuesserMenu.Begin(IsRoleValid, role => OnForgeSelected(role, forgeTarget.PlayerId));
    }

    [HideFromIl2Cpp]
    public void CheckPublish(PlayerVoteArea voteArea, MeetingHud meeting)
    {
        if (meeting.state == MeetingHud.MeetingStates.Discussion || IsPublishExempt(voteArea))
        {
            return;
        }

        if (Minigame.Instance)
        {
            return;
        }

        var inspectTarget = GameData.Instance.GetPlayerById(voteArea.PlayerId)?.Object;
        if (inspectTarget == null)
        {
            return;
        }

        if (PlayerControl.LocalPlayer.Data.Role is InspectorRole insp)
        {
            insp.playersPublished++;
            insp.RefreshButtons();
        }


        if (InspectedPlayers.TryGetValue(inspectTarget, out RoleBehaviour? publishRole) && publishRole != null)
        {
            if (OptionGroupSingleton<InspectorOptions>.Instance.DelayPublishes.Value)
            {
                inspectTarget.RpcAddModifier<InspectorToBePublishedModifier>(RoleId.Get(publishRole.GetType()));

                var notif = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Inspector.Notification.WillPublish")
                    .Replace("<player>", inspectTarget.Data.PlayerName)}</b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.InspectorInspect.LoadAsset());

                notif.AdjustNotification();
            }
            else
            {
                RpcInspectorPublish(inspectTarget, RoleId.Get(publishRole.GetType()));
            }
        }

    }

    [HideFromIl2Cpp]
    public void OnForgeSelected(RoleBehaviour role, byte targetId)
    {
        var target = GameData.Instance.GetPlayerById(targetId)?.Object;

        if (target == null)
        {
            return;
        }
        
        if (PlayerControl.LocalPlayer.Data.Role is InspectorRole insp)
        {
            insp.playersPublished++;
            insp.RefreshButtons();
        }

        if (OptionGroupSingleton<InspectorOptions>.Instance.DelayPublishes.Value)
        {
            target.RpcAddModifier<InspectorToBePublishedModifier>(RoleId.Get(role.GetType()));

            var notif = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Inspector.Notification.WillPublish")
                    .Replace("<player>", target.Data.PlayerName)}</b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.InspectorInspect.LoadAsset());

            notif.AdjustNotification();
        }
        else
        {
            RpcInspectorPublish(target, RoleId.Get(role.GetType()));
        }

        inspectGuesserMenu?.Close();
    }

    [HideFromIl2Cpp]
    public static bool IsRoleValid(RoleBehaviour role)
    {
        if (role is not ITownOfUsRole)
        {
            return false;
        }

        if (role is MayorRole)
        {
            return false;
        }

        var inspectable = (InspectorInspectableRoles)OptionGroupSingleton<InspectorOptions>.Instance.InspectableRoles.Value;
        if (role.GetRoleAlignment() is RoleAlignment.CrewmateInvestigative || role.GetRoleAlignment() is RoleAlignment.CrewmateKilling || role.GetRoleAlignment() is RoleAlignment.CrewmatePower || role.GetRoleAlignment() is RoleAlignment.CrewmateProtective || role.GetRoleAlignment() is RoleAlignment.CrewmateSupport)
        {
            return inspectable is InspectorInspectableRoles.CrewRoles || inspectable is InspectorInspectableRoles.AllRoles;
        }

        if (role.GetRoleAlignment() is RoleAlignment.ImpostorConcealing || role.GetRoleAlignment() is RoleAlignment.ImpostorKilling || role.GetRoleAlignment() is RoleAlignment.ImpostorPower || role.GetRoleAlignment() is RoleAlignment.ImpostorSupport || role.GetRoleAlignment() is RoleAlignment.NeutralBenign || role.GetRoleAlignment() is RoleAlignment.NeutralEvil || role.GetRoleAlignment() is RoleAlignment.NeutralKilling || role.GetRoleAlignment() is RoleAlignment.NeutralOutlier)
        {
            return inspectable is InspectorInspectableRoles.NonCrewRoles || inspectable is InspectorInspectableRoles.AllRoles;
        }

        return false;
    }

    [HideFromIl2Cpp]
    public void OnRoleSelected(RoleBehaviour role, byte targetId)
    {
        var target = GameData.Instance.GetPlayerById(targetId)?.Object;

        if (target == null)
        {
            return;
        }

        inspectGuesserMenu?.Close();
        InspectPlayer(target, role);
    }

    [HideFromIl2Cpp]
    public bool IsInspectExempt(PlayerVoteArea voteArea)
    {
        if (IsInspectorUnavailable() || Player.HasModifier<JailedModifier>())
        {
            return true;
        }

        if (InspectLockedThisMeeting)
        {
            return true;
        }

        if (RoundInspects >= OptionGroupSingleton<InspectorOptions>.Instance.InspectsPerMeeting.Value)
        {
            return true;
        }

        if (voteArea == null || voteArea.PlayerId == Player.PlayerId)
        {
            return true;
        }

        var votePlayer = voteArea.GetPlayer();

        if (votePlayer == null)
        {
            return true;
        }

        if (votePlayer.HasModifier<JailedModifier>() || votePlayer.IsRevealed())
        {
            return true;
        }

        var target = voteArea.GetPlayer();

        if (target == null || target.HasDied() || MonsterState.IsEaten(target.PlayerId) ||
            MonsterState.WasDigestedVictim(target.PlayerId))
        {
            return true;
        }

        if (target.HasModifier<InspectorRevealModifier>() || target.HasModifier<InspectorPublishedModifier>() || target.HasModifier<InspectorUninspectableModifier>())
        {
            return true;
        }

        if (InspectedPlayers.ContainsKey(target))
        {
            return true;
        }

        return false;
    }

    [HideFromIl2Cpp]
    public bool IsForgeExempt(PlayerVoteArea voteArea)
    {
        if (!Player.HasModifier<AllianceGameModifier>()) return true;

        if (IsInspectorUnavailable() || Player.HasModifier<JailedModifier>())
        {
            return true;
        }

        if (playersPublished >= OptionGroupSingleton<InspectorOptions>.Instance.MaxPublishUses.Value)
        {
            return true;
        }

        if (voteArea == null || voteArea.PlayerId == Player.PlayerId)
        {
            return true;
        }

        var target = voteArea.GetPlayer();

        if (target == null || target.HasDied() || MonsterState.IsEaten(target.PlayerId) ||
            MonsterState.WasDigestedVictim(target.PlayerId))
        {
            return true;
        }

        if (target.HasModifier<InspectorPublishedModifier>() || target.HasModifier<InspectorToBePublishedModifier>())
        {
            return true;
        }

        return false;
    }

    [HideFromIl2Cpp]
    public bool IsPublishExempt(PlayerVoteArea voteArea)
    {
        if (IsInspectorUnavailable() || Player.HasModifier<JailedModifier>())
        {
            return true;
        }

        if (playersPublished >= OptionGroupSingleton<InspectorOptions>.Instance.MaxPublishUses.Value)
        {
            return true;
        }

        if (voteArea == null || voteArea.PlayerId == Player.PlayerId)
        {
            return true;
        }

        var target = voteArea.GetPlayer();

        if (target == null || target.HasDied() || MonsterState.IsEaten(target.PlayerId) ||
            MonsterState.WasDigestedVictim(target.PlayerId))
        {
            return true;
        }

        if (target.HasModifier<InspectorPublishedModifier>() || target.HasModifier<InspectorToBePublishedModifier>())
        {
            return true;
        }

        if (!InspectedPlayers.ContainsKey(target))
        {
            return true;
        }

        return false;
    }

    [MethodRpc((uint)DivaniRpcCalls.InspectorPublish)]
    public static void RpcInspectorPublish(PlayerControl inspected, ushort publishRole)
    {
        if (Minigame.Instance)
        {
            Minigame.Instance.Close();
        }

        if (PlayerControl.LocalPlayer.Data.Role is InspectorRole insp)
        {
            inspected.RemoveModifier<InspectorRevealModifier>();
            insp.RefreshButtons();
        }

        Coroutines.Start(MiscUtils.CoFlash(DivaniColors.Inspector));
        TouAudio.PlaySound(TouAudio.GlitchSound);

        var notif = Helpers.CreateAndShowNotification(
            $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Inspector.Notification.InformationWasPublished")
            .Replace("<player>", inspected.Data.PlayerName)}</b>",
            Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.InspectorInspect.LoadAsset());

        notif.AdjustNotification();

        InspectedPlayers.Remove(inspected);

        inspected.AddModifier<InspectorPublishedModifier>(RoleManager.Instance.GetRole((RoleTypes)publishRole));
        
    }

    [HideFromIl2Cpp]
    public void InspectPlayer(PlayerControl inspected, RoleBehaviour inspectRole) //not static because of the GenButtons line
    {
        if (inspected.Data.Role.Role == inspectRole.Role)
        {
            Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Doomsayer));

            var notif = Helpers.CreateAndShowNotification(
                $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Inspector.Notification.InspectTrue")
                .Replace("<player>", inspected.Data.PlayerName).Replace("<role>", $"{inspectRole.NameColor.ToTextColor()}{inspectRole.GetRoleName()}</color>")}</b>",
                Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.InspectorInspect.LoadAsset());

            notif.AdjustNotification();

            InspectedPlayers[inspected] = inspectRole;
            inspected.AddModifier<InspectorRevealModifier>(inspectRole); //should only happen on the inspector's side
        }
        else
        {
            Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Impostor));

            var notif = Helpers.CreateAndShowNotification(
                $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Inspector.Notification.InspectFalse")
                .Replace("<player>", inspected.Data.PlayerName).Replace("<role>", $"{inspectRole.NameColor.ToTextColor()}{inspectRole.GetRoleName()}</color>")}</b>",
                Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.InspectorInspect.LoadAsset());

            notif.AdjustNotification();

            if (OptionGroupSingleton<InspectorOptions>.Instance.LockoutOnWrongInspect.Value)
            {
                InspectLockedThisMeeting = true;
                RefreshButtons();
            }

            playersPublished++;
            RefreshButtons();
        }

        RoundInspects++;

        RefreshButtons();
    }

    public void RefreshButtons()
    {
        Coroutines.Start(CoRefreshButtons());
    }

    [HideFromIl2Cpp]
    private System.Collections.IEnumerator CoRefreshButtons()
    {
        // wait until the guesser overlay has actually closed
        while (Minigame.Instance != null)
        {
            yield return null;
        }
        yield return null; // one extra frame for the UI state to settle

        var meeting = MeetingHud.Instance;
        if (meeting == null) yield break;

        if (IsInspectorUnavailable())
        {
            publishMenu?.HideButtons();
            inspectMenu?.HideButtons();
            forgeMenu?.HideButtons();
            yield break;
        }

        publishMenu?.GenButtons(meeting, true);
        inspectMenu?.GenButtons(meeting, true);
        forgeMenu?.GenButtons(meeting, true);
    }


}