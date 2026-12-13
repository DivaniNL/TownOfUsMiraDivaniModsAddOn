using System;
using System.Linq;
using System.Text;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities;
using Reactor.Networking.Attributes;
using Reactor.Utilities.Extensions;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Crewmate.CrewmateSupport;
using DivaniMods.Modules.Monster;
using DivaniMods.Options.Roles.Crewmate.CrewmateSupport;
using DivaniMods.Interfaces;
using TownOfUs;
using TownOfUs.Assets;
using TownOfUs.Extensions;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Modules;
using TownOfUs.Modules.Wiki;
using TownOfUs.Options;
using TownOfUs.Patches.Options;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Roles.Crewmate.CrewmateSupport;

public sealed class TelecomRole(IntPtr cppPtr)
    : CrewmateRole(cppPtr), IDivaniRole, IWikiDiscoverable, IDoomable
{
    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Telecom", "Telecom");
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Telecom.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Telecom.MedDescription");
    public string RoleLongDescription => MiraLocaleManager.Get("DivaniMods.Role.Telecom.LongDescription");
    public Color RoleColor => DivaniColors.Telecom;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateSupport;

    public DoomableType DoomHintType => DoomableType.Trickster;

    public string GetAdvancedDescription() => RoleLongDescription + MiscUtils.AppendOptionsText(GetType());

    [HideFromIl2Cpp] public List<CustomButtonWikiDescription> Abilities { get; } =
    [
        new(
            MiraLocaleManager.Get("DivaniMods.Role.Telecom.Ability.Transmission"),
            MiraLocaleManager.Get("DivaniMods.Role.Telecom.Ability.Transmission.Description"),
            DivaniAssets.TelecomTransmissionButton
        )
    ];

    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = MiraAPI.Utilities.Assets.TmpSpriteUtils.CreateSpriteAsset(DivaniAssets.TelecomIcon.LoadAsset(), "DivaniMod.Role.Crewmate.Telecom", 1.45f),
        Icon = DivaniAssets.TelecomIcon,
        IntroSound = DivaniAssets.TelecomIntroSound,
        MaxRoleCount = 1,
    };

    public byte TargetId { get; set; } = byte.MaxValue;
    public byte PendingMeetingTargetId { get; set; } = byte.MaxValue;
    public bool TransmittedThisRound { get; set; }

    private MeetingMenu? _meetingMenu;
    private byte _localSelectedId = byte.MaxValue;

    private static bool MeetingMode =>
        OptionGroupSingleton<TelecomOptions>.Instance.TargetSelection.Value ==
        TelecomTargetSelectionOptions.Meeting;

    [HideFromIl2Cpp]
    public StringBuilder SetTabText()
    {
        var sb = ITownOfUsRole.SetNewTabText(this);
        var target = TargetId != byte.MaxValue ? GameData.Instance.GetPlayerById(TargetId)?.Object : null;
        if (target != null && target.Data != null)
        {
            var transmittingText = MiraLocaleManager.Get("DivaniMods.Role.Telecom.Tab.Transmitting")
                .Replace("<player>", target.Data.PlayerName);
            sb.AppendLine($"{DivaniColors.Telecom.ToTextColor()}<b>{transmittingText}</b></color>");
        }
        else
        {
             sb.AppendLine($"{DivaniColors.Telecom.ToTextColor()}<b>{MiraLocaleManager.Get("DivaniMods.Role.Telecom.Tab.NoActiveTransmission")}</b></color>");
        }

        return sb;
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);

        TargetId = byte.MaxValue;
        PendingMeetingTargetId = byte.MaxValue;
        TransmittedThisRound = false;
        _localSelectedId = byte.MaxValue;

        if (Player.AmOwner && MeetingMode)
        {
            _meetingMenu = new MeetingMenu(
                this,
                OnMeetingToggle,
                MeetingAbilityType.Toggle,
                DivaniAssets.TelecomTransmissionMeeting,
                DivaniAssets.TelecomTransmissionMeeting,
                IsExempt,
                activeColor: DivaniColors.Telecom,
                disabledColor: Color.gray,
                hoverColor: Color.white)
            {
                Position = new Vector3(-0.40f, 0f, -3f),
            };
        }
    }

    public override void OnMeetingStart()
    {
        RoleBehaviourStubs.OnMeetingStart(this);

        if (!Player.AmOwner || _meetingMenu == null)
        {
            return;
        }

        _localSelectedId = byte.MaxValue;

        var usable = !Player.HasDied() && !Player.HasModifier<JailedModifier>() && !TransmittedThisRound;
        var hud = MeetingHud.Instance;
        if (hud != null)
        {
            _meetingMenu.GenButtons(hud, usable);
        }
    }

    public override void OnVotingComplete()
    {
        RoleBehaviourStubs.OnVotingComplete(this);

        if (Player.AmOwner && _meetingMenu != null)
        {
            _meetingMenu.HideButtons();
        }
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);

        if (Player.AmOwner)
        {
            _meetingMenu?.Dispose();
            _meetingMenu = null;
        }
    }

    private bool IsExempt(PlayerVoteArea voteArea)
    {
        var target = GameData.Instance.GetPlayerById(voteArea.PlayerId)?.Object;
        return target == null ||
               target.Data == null ||
               target.Data.Disconnected ||
               target.Data.IsDead ||
               target.PlayerId == Player.PlayerId ||
               target.PlayerId == TargetId ||
               target.HasModifier<JailedModifier>();
    }

    private void OnMeetingToggle(PlayerVoteArea voteArea, MeetingHud hud)
    {
        if (hud.state == MeetingHud.MeetingStates.Discussion || IsExempt(voteArea) || _meetingMenu == null)
        {
            return;
        }

        if (_localSelectedId == voteArea.PlayerId)
        {
            _meetingMenu.Actives[voteArea.PlayerId] = false;
            _localSelectedId = byte.MaxValue;
            RpcSetPendingMeetingTarget(Player, byte.MaxValue);
            return;
        }

        if (_localSelectedId != byte.MaxValue)
        {
            _meetingMenu.Actives[_localSelectedId] = false;
        }

        _localSelectedId = voteArea.PlayerId;
        _meetingMenu.Actives[voteArea.PlayerId] = true;
        SoundManager.Instance.PlaySound(DivaniAssets.TelecomTransmissionSound.LoadAsset(), false);
        RpcSetPendingMeetingTarget(Player, voteArea.PlayerId);
    }

    public static bool IsValidTarget(PlayerControl? target, PlayerControl telecom)
    {
        if (target == null || telecom == null || target.Data == null)
        {
            return false;
        }

        if (target.Data.IsDead || target.Data.Disconnected || target.PlayerId == telecom.PlayerId)
        {
            return false;
        }

        return true;
    }

    private static void ClearLink(PlayerControl telecom)
    {
        foreach (var pc in PlayerControl.AllPlayerControls.ToArray())
        {
            if (pc == null || !pc.HasModifier<TelecomChatModifier>())
            {
                continue;
            }

            var mod = pc.GetModifier<TelecomChatModifier>();
            if (mod == null)
            {
                continue;
            }

            if (pc.PlayerId == telecom.PlayerId || (mod.Partner != null && mod.Partner.PlayerId == telecom.PlayerId))
            {
                pc.RemoveModifier<TelecomChatModifier>();
            }
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.TelecomSetTransmission)]
    public static void RpcSetTransmission(PlayerControl telecom, byte targetId)
    {
        if (telecom?.Data?.Role is not TelecomRole role)
        {
            return;
        }

        var existing = telecom.GetModifier<TelecomChatModifier>();
        var oldPartner = existing?.Partner;
        if (oldPartner != null && oldPartner.PlayerId != targetId)
        {
            oldPartner.RemoveModifier<TelecomChatModifier>();
        }

        var target = targetId != byte.MaxValue ? GameData.Instance.GetPlayerById(targetId)?.Object : null;
        if (!IsValidTarget(target, telecom))
        {
            role.TargetId = byte.MaxValue;
            if (existing != null)
            {
                telecom.RemoveModifier<TelecomChatModifier>();
            }

            return;
        }

        role.TargetId = targetId;

        var telMod = existing ?? telecom.AddModifier<TelecomChatModifier>();
        if (telMod != null)
        {
            telMod.AmTelecom = true;
            telMod.Partner = target;
        }

        var tgtMod = target!.GetModifier<TelecomChatModifier>() ?? target!.AddModifier<TelecomChatModifier>();
        if (tgtMod != null)
        {
            tgtMod.AmTelecom = false;
            tgtMod.Partner = telecom;
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.TelecomClearTransmission)]
    public static void RpcClearTransmission(PlayerControl telecom)
    {
        if (telecom?.Data?.Role is TelecomRole role)
        {
            role.TargetId = byte.MaxValue;
        }

        if (telecom != null)
        {
            ClearLink(telecom);
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.TelecomSetPendingMeetingTarget)]
    public static void RpcSetPendingMeetingTarget(PlayerControl telecom, byte targetId)
    {
        if (telecom?.Data?.Role is TelecomRole role)
        {
            role.PendingMeetingTargetId = targetId;
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.TelecomSendChat)]
    public static void RpcSendTelecomChat(PlayerControl sender, string text)
    {
        if (LobbyBehaviour.Instance)
        {
            MiscUtils.RunAnticheatWarning(sender);
            return;
        }

        if (sender == null || MonsterState.IsEaten(sender.PlayerId) ||
            !sender.HasModifier<TelecomChatModifier>())
        {
            return;
        }

        var mod = sender.GetModifier<TelecomChatModifier>();
        if (mod == null)
        {
            return;
        }

        var partner = mod.Partner;
        var local = PlayerControl.LocalPlayer;
        if (local == null || local.Data == null || sender.Data == null)
        {
            return;
        }

        var localInvolved = local == sender || (partner != null && local == partner);
        var deadKnows = GameHistory.IsFullyDead(local) &&
                        OptionGroupSingleton<PostmortemOptions>.Instance.TheDeadKnow;

        if (!localInvolved && !deadKnows)
        {
            return;
        }

        var anonymous = OptionGroupSingleton<TelecomOptions>.Instance.Anonymous;

        var hideSender = anonymous && mod.AmTelecom && local != sender;
        var basePlayer = hideSender ? local.Data : sender.Data;
        var displayName = hideSender
            ? MiraLocaleManager.Get("DivaniMods.Role.Telecom", "Telecom")
            : sender.Data.PlayerName;

        var chat = HudManager.InstanceExists ? HudManager.Instance.Chat : null;
        if (chat == null)
        {
            return;
        }

        var originalSound = chat.messageSound;
        chat.messageSound = SilentClip;

        var chatName = MiraLocaleManager.Get("DivaniMods.Role.Telecom.Chat.Name")
            .Replace("<player>", displayName);

        MiscUtils.AddTeamChat(
            basePlayer,
            $"<color=#{DivaniColors.Telecom.ToHtmlStringRGBA()}>{chatName}</color>",
            text, blackoutText: false, bubbleType: BubbleType.None, onLeft: !sender.AmOwner);

        chat.messageSound = originalSound;

        if (TeamChatPatches.PrivateChatDot != null)
        {
            TeamChatPatches.PrivateChatDot.sprite = DivaniAssets.TelecomChatBubble.LoadAsset();
        }

        if (local != sender && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySound(DivaniAssets.TelecomMessageSound.LoadAsset(), false);
        }
    }

    private static AudioClip? _silentClip;

    private static AudioClip SilentClip
    {
        get
        {
            if (_silentClip == null)
            {
                _silentClip = AudioClip.Create("TelecomSilent", 1, 1, 44100, false);
                _silentClip.hideFlags = HideFlags.HideAndDontSave;
            }

            return _silentClip;
        }
    }
}