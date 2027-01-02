using System;
using System.Text;
using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using Reactor.Utilities.Extensions;
using TMPro;
using DivaniMods.Interfaces;
using DivaniMods.Options.Roles.Neutral.NeutralEvil;
using TownOfUs;
using TownOfUs.Assets;
using TownOfUs.Extensions;
using TownOfUs.Interfaces;
using TownOfUs.Modules.Wiki;
using TownOfUs.Options;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Neutral;
using TownOfUs.Utilities;
using UnityEngine;
using DivaniMods.Assets;
using MiraAPI.Utilities.Assets;

namespace DivaniMods.Roles.Neutral.NeutralEvil;

public sealed class OpportunistRole(IntPtr cppPtr)
    : NeutralRole(cppPtr), IDivaniRole, IWikiDiscoverable, IDoomable, IGuessable, IProgressTally, INeutralEvilWinOutcomeRole
{
    public static Dictionary<byte, OpportunistRole> ActiveOpportunists { get; } = new();

    // Per-meeting state
    public byte? CurrentMeetingTargetId { get; set; }
    public bool VotedThisMeeting { get; set; }
    public bool WildcardActiveThisMeeting { get; set; }
    public bool PendingWildcardSkip { get; set; }

    // Cumulative state
    public int VotesCollected { get; set; }
    public bool MetThreshold { get; set; }
    public bool AboutToWin { get; set; }
    public bool WildcardUsed { get; set; }

    [HideFromIl2Cpp] public PlayerVoteArea? WildcardButton { get; set; }

    public DoomableType DoomHintType => DoomableType.Trickster;
    public bool CanBeGuessed => true;

    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Opportunist", "Opportunist");
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Opportunist.MedDescription");
    public string RoleLongDescription => MiraLocaleManager.Get("DivaniMods.Role.Opportunist.LongDescription");
    public Color RoleColor => DivaniColors.Opportunist;

    public LoadableAsset<Sprite> WinIcon => DivaniAssets.OpportunistIcon;
    public ModdedRoleTeams Team => ModdedRoleTeams.Custom;
    public RoleAlignment RoleAlignment => RoleAlignment.NeutralEvil;
    public bool HasImpostorVision => false;

    public string GetAdvancedDescription()
    {
        var maxVotes = (int)OptionGroupSingleton<OpportunistOptions>.Instance.MaxVotesPerMeeting;

        return MiraLocaleManager.Get("DivaniMods.Role.Opportunist.AdvancedDescription")
            .Replace("<max>", maxVotes.ToString(TownOfUsPlugin.Culture))
            + MiscUtils.AppendOptionsText(GetType());
    }

    [HideFromIl2Cpp] public List<CustomButtonWikiDescription> Abilities { get; } =
    [
        new(
            MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Ability.Wildcard"),
            MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Ability.Wildcard.Description"),
            DivaniAssets.OpportunistIcon
        )
    ];

    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = MiraAPI.Utilities.Assets.TmpSpriteUtils.CreateSpriteAsset(DivaniAssets.OpportunistIcon.LoadAsset(), "DivaniMod.Role.Neutral.Opportunist", 1.45f),
        Icon = DivaniAssets.OpportunistIcon,
        IntroSound = DivaniAssets.OpportunistIntroSound,
        GhostRole = (RoleTypes)RoleId.Get<NeutralGhostRole>(),
        MaxRoleCount = 1,
    };

    public override void SpawnTaskHeader(PlayerControl playerControl)
    {
        if (playerControl != PlayerControl.LocalPlayer)
        {
            return;
        }

        var task = PlayerTask.GetOrCreateTask<ImportantTextTask>(playerControl, 0);
        task.Text = $"{TownOfUsColors.Neutral.ToTextColor()}{MiraLocaleManager.Get("NeutralEvilTaskHeader")}</color>";
        task.name = "NeutralRoleText";
    }

    public string GetVoteTally()
    {
        var needed = (int)OptionGroupSingleton<OpportunistOptions>.Instance.VotesNeeded;
        var capped = Math.Min(VotesCollected, needed);
        return $"{DivaniColors.Opportunist.ToTextColor()}({capped}/{needed})</color>";
    }

    public bool ProgressOnName(bool localDead, bool inMeeting, bool amOwner, out string progress)
    {
        if (amOwner || (localDead && OptionGroupSingleton<GeneralOptions>.Instance.TheDeadKnow))
        {
            progress = GetVoteTally();
            return true;
        }

        progress = string.Empty;
        return false;
    }

    public string ProgressOnSummaryNormal => GetVoteTally();

    public string ProgressOnSummaryDetailed
    {
        get
        {
            var needed = (int)OptionGroupSingleton<OpportunistOptions>.Instance.VotesNeeded;
            var capped = Math.Min(VotesCollected, needed);

            return MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Progress.VotesCollected")
                .Replace("<count>", capped.ToString(TownOfUsPlugin.Culture))
                .Replace("<needed>", needed.ToString(TownOfUsPlugin.Culture));
        }
    }

    [HideFromIl2Cpp]
    public StringBuilder SetTabText()
    {
        var stringB = ITownOfUsRole.SetNewTabText(this);
        var needed = (int)OptionGroupSingleton<OpportunistOptions>.Instance.VotesNeeded;
        var maxPerMeeting = (int)OptionGroupSingleton<OpportunistOptions>.Instance.MaxVotesPerMeeting;
        var capped = Math.Min(VotesCollected, needed);
        var votesText = MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Progress.VotesCollected")
            .Replace("<count>", capped.ToString(TownOfUsPlugin.Culture))
            .Replace("<needed>", needed.ToString(TownOfUsPlugin.Culture));

        stringB.AppendLine($"<b>{votesText}</b>");

        var maxVotesText = MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Tab.MaxVotesPerMeeting")
            .Replace("<max>", maxPerMeeting.ToString(TownOfUsPlugin.Culture));

        stringB.AppendLine($"<b>{maxVotesText}</b>");

        if (OptionGroupSingleton<OpportunistOptions>.Instance.CanUseWildcard)
        {
            var wildcardText = WildcardUsed
                ? MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Tab.WildcardUsed")
                : MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Tab.WildcardAvailable");

            stringB.AppendLine($"<b>{wildcardText}</b>");
        }

        return stringB;
    }

    public override void Initialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Initialize(this, targetPlayer);
        ActiveOpportunists[targetPlayer.PlayerId] = this;
        CurrentMeetingTargetId = null;
        VotedThisMeeting = false;
        WildcardActiveThisMeeting = false;
        PendingWildcardSkip = false;
        VotesCollected = 0;
        MetThreshold = false;
        AboutToWin = false;
        WildcardUsed = false;
        WildcardButton = null;
        AboutToTorment = false;
        HasKilled = false;
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        if (targetPlayer != null && ActiveOpportunists.TryGetValue(targetPlayer.PlayerId, out var current) && current == this)
        {
            ActiveOpportunists.Remove(targetPlayer.PlayerId);
        }
        TouRoleUtils.ClearTaskHeader(Player);
    }

    public override void OnMeetingStart()
    {
        RoleBehaviourStubs.OnMeetingStart(this);

        WildcardActiveThisMeeting = false;
        PendingWildcardSkip = false;
        WildcardButton = null;

        var meeting = MeetingHud.Instance;
        if (Player == null || !Player.AmOwner || meeting == null || WildcardUsed ||
            !OptionGroupSingleton<OpportunistOptions>.Instance.CanUseWildcard)
        {
            return;
        }

        var skip = meeting.SkipVoteButton;
        if (skip == null || skip.transform.parent == null)
        {
            return;
        }

        WildcardButton = Instantiate(skip, skip.transform.parent);
        WildcardButton.Parent = meeting;
        WildcardButton.SetPlayerId(250);
        WildcardButton.transform.localPosition = skip.transform.localPosition + new Vector3(0f, -0.17f, 0f);

        var translator = WildcardButton.gameObject.GetComponentInChildren<TextTranslatorTMP>();
        if (translator != null)
        {
            translator.Destroy();
        }

        var tmp = WildcardButton.gameObject.GetComponentInChildren<TextMeshPro>();
        if (tmp != null)
        {
            tmp.text = MiraLocaleManager.Get("DivaniMods.Role.Opportunist.Button.Wildcard");
        }

        WildcardButton.gameObject.name = "button_wildcardButton";

        skip.transform.localPosition += new Vector3(0f, 0.20f, 0f);
    }

    public void FixedUpdate()
    {
        if (Player == null || Player.Data == null || Player.Data.Role is not OpportunistRole)
        {
            return;
        }

        var meeting = MeetingHud.Instance;
        if (!Player.AmOwner || meeting == null || WildcardButton == null)
        {
            return;
        }

        if (PendingWildcardSkip && meeting.state == MeetingHud.MeetingStates.NotVoted)
        {
            PendingWildcardSkip = false;
            if (meeting.SkipVoteButton != null)
            {
                meeting.SkipVoteButton.gameObject.GetComponentInChildren<PassiveButton>()?.OnClick.Invoke();
            }
        }

        WildcardButton.gameObject.SetActive(!WildcardUsed && meeting.state == MeetingHud.MeetingStates.NotVoted);

        if (!WildcardButton.gameObject.active)
        {
            return;
        }

        if (meeting.state == MeetingHud.MeetingStates.Discussion &&
            meeting.discussionTimer < GameOptionsManager.Instance.currentNormalGameOptions.DiscussionTime)
        {
            WildcardButton.SetDisabled();
        }
        else
        {
            WildcardButton.SetEnabled();
        }

        if (meeting.SkipVoteButton != null)
        {
            WildcardButton.VoteComplete = meeting.SkipVoteButton.VoteComplete;
        }
    }

    public override bool CanUse(IUsable usable)
    {
        if (!GameManager.Instance.LogicUsables.CanUse(usable, Player))
        {
            return false;
        }

        var console = usable.TryCast<Console>()!;
        return console == null || console.AllowImpostor;
    }

    public bool ReachedWinCondition => MetThreshold;

    public NeutralEvilWinOutcome WinOutcome => OptionGroupSingleton<OpportunistOptions>.Instance.WinOutcome;

    public NeutralEvilWinOutcome EffectiveWinOutcome => WinOutcome;

    public bool AboutToTorment { get; set; }

    public bool HasKilled { get; set; }

    public bool WinConditionMet()
    {
        return WinOutcome is NeutralEvilWinOutcome.EndsGame && MetThreshold;
    }

    public override bool DidWin(GameOverReason gameOverReason) => MetThreshold;

    public static void ClearAndReload()
    {
        ActiveOpportunists.Clear();
    }
}