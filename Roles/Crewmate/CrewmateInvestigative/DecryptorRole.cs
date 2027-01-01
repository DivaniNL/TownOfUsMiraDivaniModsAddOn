using AmongUs.GameOptions;
using System.Linq;
using System.Runtime.InteropServices;
using DivaniMods.Assets;
using DivaniMods.Interfaces;
using DivaniMods.Modules.Localization;
using DivaniMods.Modifiers.Crewmate.CrewmateInvestigative;
using DivaniMods.Options.Roles.Crewmate.CrewmateInvestigative;
using Il2CppInterop.Runtime.Attributes;
using Il2CppSystem.Runtime.InteropServices;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Utilities;
using Reactor.Networking.Attributes;
using TownOfUs;
using TownOfUs.Extensions;
using TownOfUs.Modules;
using TownOfUs.Modules.Components;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Utilities;
using UnityEngine;
using TownOfUs.Modifiers;
using System.Text;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Assets;
using MiraAPI.Hud;
using TownOfUs.Buttons;
using Reactor.Utilities;
using System.Globalization;
using TownOfUs.Modifiers.Game.Alliance;
using Reactor.Utilities.Extensions;

namespace DivaniMods.Roles.Crewmate.CrewmateInvestigative;

public sealed class DecryptorRole(IntPtr cppPtr) : CrewmateRole(cppPtr), IDivaniRole, IWikiDiscoverable, IDoomable
{
    private MeetingMenu? guessMenu;

    public Color RoleColor => DivaniColors.Decryptor;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateInvestigative;

    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Decryptor", "Decryptor");
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Decryptor.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Decryptor.MedDescription");
    public string RoleLongDescription => MiraLocaleManager.Get("DivaniMods.Role.Decryptor.LongDescription");

    public DoomableType DoomHintType => DoomableType.Insight;

    public string GetAdvancedDescription() =>
        MiraLocaleManager.Get("DivaniMods.Role.Decryptor.AdvancedDescription") +
        MiscUtils.AppendOptionsText(GetType());

    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(DivaniAssets.DecryptorIcon.LoadAsset(), "DivaniMod.Role.Crewmate.Decryptor", 1.45f),
        Icon = DivaniAssets.DecryptorIcon,
        IntroSound = TouAudio.GlitchSound,
        MaxRoleCount = 1,
        OptionsScreenshot = DivaniAssets.DecryptorBanner
    };


    public static Dictionary<byte, HashSet<char>> RevealedLetters { get; } = [];
    private static readonly Dictionary<byte, HashSet<char>> WrongLetters = [];
    private static int GuessesThisMeeting;
    private static int BonusGuesses;
    private static byte? SelectedTarget;

    public static int TasksTowardCompletion {get; set;}
    private static readonly Dictionary<byte, int> LettersRevealedPerTarget = [];
    private static TouchScreenKeyboard? keyboard;

    [HideFromIl2Cpp]
    public StringBuilder SetTabText()
    {
        var stringB = ITownOfUsRole.SetNewTabText(this);

        return stringB;
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);

        ResetProgress();

        guessMenu = new MeetingMenu(
            this,
            OpenGuessMenu,
            MeetingAbilityType.Click,
            DivaniAssets.InspectorInspect,
            null!,
            IsGuessExempt,
            hoverColor: RoleColor);
    }

    public override void OnMeetingStart()
    {
        RoleBehaviourStubs.OnMeetingStart(this);
        var baseGuesses = (int)OptionGroupSingleton<DecryptorOptions>.Instance.GuessesPerMeeting.Value;
        BonusGuesses -= Math.Max(0, GuessesThisMeeting - baseGuesses);
        GuessesThisMeeting = 0;
        SelectedTarget = null;

        var meeting = MeetingHud.Instance;
        if (Player.AmOwner && meeting != null && !Player.HasDied())
        {
            guessMenu?.GenButtons(meeting, true);
        }
    }

    private static void ResetProgress()
    {
        RevealedLetters.Clear();
        WrongLetters.Clear();
        GuessesThisMeeting = 0;
        BonusGuesses = 0;
        SelectedTarget = null;
        LettersRevealedPerTarget.Clear();
        TasksTowardCompletion = 0;
    }

    public static Dictionary<byte, string> SpawnRoleNames { get; } = [];

    public static void SnapshotSpawnRoles()
    {
        SpawnRoleNames.Clear();
        ResetProgress();

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player == null || player.Data?.Role == null) continue;
            SpawnRoleNames[player.PlayerId] = CipherNames.Get(player.Data.Role).ToUpperInvariant();
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.DecryptorAlert)]
    public static void RpcDecryptorAlert(PlayerControl target)
    {
        if (!target.AmOwner) return;

        var notif = Helpers.CreateAndShowNotification(
            $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Decryptor.Notification.TargetAlert")}</b>",
            Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.DecryptorIcon.LoadAsset());

        notif.AdjustNotification();

        Coroutines.Start(MiscUtils.CoFlash(DivaniColors.Decryptor));
    }

    public static void AddBonusGuess()
    {
        BonusGuesses++;
    }

    private static char Normalize(char c)
    {
        c = char.ToUpperInvariant(c);
        return c == '\u00D1' ? c : c.ToString().Normalize(NormalizationForm.FormD)[0];
    }

    private static bool IsSolved(byte playerId) =>
        SpawnRoleNames.TryGetValue(playerId, out var name) &&
        RevealedLetters.TryGetValue(playerId, out var known) &&
        name.Where(char.IsLetter).All(c => known.Contains(Normalize(c)));

    private static int Misses(byte playerId) =>
        WrongLetters.TryGetValue(playerId, out var wrong) ? wrong.Count : 0;

    private static bool IsLocked(byte playerId) =>
        Misses(playerId) >= (int)OptionGroupSingleton<DecryptorOptions>.Instance.MaxWrongLetters.Value;

    private static int GuessesLeft =>
        (int)OptionGroupSingleton<DecryptorOptions>.Instance.GuessesPerMeeting.Value +
        BonusGuesses - GuessesThisMeeting;

    public static string? GetPattern(byte playerId)
    {
        if (!SpawnRoleNames.TryGetValue(playerId, out var name))
            return null;

        string pattern;
        if (IsSolved(playerId))
        {
            pattern = name;
        }
        else
        {
            RevealedLetters.TryGetValue(playerId, out var known);
            var parts = new List<string>();

            foreach (var c in name)
            {
                if (char.IsLetter(c) && known?.Contains(Normalize(c)) == true)
                    parts.Add(c.ToString());
                else if (parts.Count == 0 || parts[^1] != "...")
                    parts.Add("...");
            }

            pattern = string.Join(" ", parts);
        }

        if (WrongLetters.TryGetValue(playerId, out var wrong))
            pattern += $"  <color=#FF5555>{string.Join("", wrong)}</color>";

        return pattern;
    }

    [HideFromIl2Cpp]
    public bool IsGuessExempt(PlayerVoteArea voteArea)
    {
        if (voteArea == null || voteArea.PlayerId == Player.PlayerId || Player.HasModifier<JailedModifier>())
            return true;

        var target = voteArea.GetPlayer();
        var id = voteArea.PlayerId;

        return target == null || target.HasDied() || !SpawnRoleNames.ContainsKey(id) ||
               IsSolved(id) || IsLocked(id) || GuessesLeft <= 0;
    }

    [HideFromIl2Cpp]
    public void OpenGuessMenu(PlayerVoteArea voteArea, MeetingHud meeting)
    {
        if (meeting.state == MeetingHud.MeetingStates.Discussion || Minigame.Instance || IsGuessExempt(voteArea))
            return;

        SelectedTarget = voteArea.PlayerId;
        Notify("SelectPlayer", voteArea.PlayerId, ' ');

        if (OperatingSystem.IsAndroid())
            keyboard = TouchScreenKeyboard.Open("", TouchScreenKeyboardType.Default);
    }

    public static void HandleLetterInput()
    {
        if (SelectedTarget is not { } targetId || PlayerControl.LocalPlayer.Data.Role is not DecryptorRole role ||
            PlayerControl.LocalPlayer.HasDied() || HudManager.Instance.Chat.IsOpenOrOpening)
            return;

        var typed = OperatingSystem.IsAndroid() ? keyboard?.text : Input.inputString;
        if (string.IsNullOrEmpty(typed) || !char.IsLetter(typed[0]))
            return;

        var target = GameData.Instance.GetPlayerById(targetId)?.Object;
        if (target == null || target.HasDied() || GuessesLeft <= 0 || IsSolved(targetId) || IsLocked(targetId))
        {
            SelectedTarget = null;
            return;
        }

        var letter = Normalize(typed[0]);
        if (keyboard != null) { keyboard.active = false; keyboard = null; }

        if (!RevealedLetters.TryGetValue(targetId, out var known))
            RevealedLetters[targetId] = known = [];

        // Repeating a letter costs nothing
        if (known.Contains(letter) || (WrongLetters.TryGetValue(targetId, out var old) && old.Contains(letter)))
            return;

        // Vowels can't be guessed at all when the option is on
        if (OptionGroupSingleton<DecryptorOptions>.Instance.DisableVowelGuessing.Value && IsVowel(letter))
        {
            Notify("VowelBlocked", targetId, letter);
            return;
        }

        GuessesThisMeeting++;
        SelectedTarget = null;

        if (SpawnRoleNames[targetId].Any(c => char.IsLetter(c) && Normalize(c) == letter))
        {
            known.Add(letter);
            Notify(IsSolved(targetId) ? "Solved" : "Hit", targetId, letter);
            CountRevealForAlert(targetId);
        }
        else
        {
            if (!WrongLetters.TryGetValue(targetId, out var wrong))
                WrongLetters[targetId] = wrong = [];
            wrong.Add(letter);
            Notify(IsLocked(targetId) ? "Locked" : "Miss", targetId, letter);
        }

        Coroutines.Start(role.CoRefreshButtons());
    }

    private static void CountRevealForAlert(byte targetId)
    {
        if (!LettersRevealedPerTarget.TryGetValue(targetId, out var count))
        {
            count = 0;
        }

        count++;
        LettersRevealedPerTarget[targetId] = count;

        if (count == (int)OptionGroupSingleton<DecryptorOptions>.Instance.LettersForAlert.Value)
        {
            var target = GameData.Instance.GetPlayerById(targetId)?.Object;
            if (target != null)
            {
                RpcDecryptorAlert(target);
            }
        }
    }

    private static bool IsVowel(char c) => c is 'A' or 'E' or 'I' or 'O' or 'U';

    private static void Notify(string key, byte targetId, char letter)
    {
        var name = GameData.Instance.GetPlayerById(targetId)?.PlayerName ?? "?";
        var notif = Helpers.CreateAndShowNotification(
            $"<b>{MiraLocaleManager.Get($"DivaniMods.Role.Decryptor.Notification.{key}")
                .Replace("<player>", name).Replace("<letter>", letter.ToString())
                .Replace("<left>", GuessesLeft.ToString())}</b>",
            Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.DecryptorIcon.LoadAsset());
        notif.AdjustNotification();
    }

    [HideFromIl2Cpp]
    private System.Collections.IEnumerator CoRefreshButtons()
    {
        while (Minigame.Instance != null)
            yield return null;
        yield return null;

        if (MeetingHud.Instance != null)
            guessMenu?.GenButtons(MeetingHud.Instance, true);
    }
}
