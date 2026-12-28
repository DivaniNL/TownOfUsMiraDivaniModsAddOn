using AmongUs.GameOptions;
using System.Linq;
using DivaniMods.Assets;
using DivaniMods.Interfaces;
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


    public static Dictionary<byte, List<char>> KnownCharacters {get; private set;} = [];
    private static int LettersRevealed;

    public static int TasksTowardCompletion {get; set;}

    [HideFromIl2Cpp]
    public StringBuilder SetTabText()
    {
        var stringB = ITownOfUsRole.SetNewTabText(this);

        return stringB;
    }

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);

        KnownCharacters.Clear();
        LettersRevealed = 0;
        TasksTowardCompletion = 0;
    }

    public static Dictionary<byte, string> SpawnRoleNames { get; } = [];

    public static void SnapshotSpawnRoles()
    {
        SpawnRoleNames.Clear();
        KnownCharacters.Clear();
        LettersRevealed = 0;
        TasksTowardCompletion = 0;

        foreach (var player in PlayerControl.AllPlayerControls)
        {
            if (player == null || player.Data?.Role == null) continue;
            SpawnRoleNames[player.PlayerId] = player.Data.Role.GetRoleName().ToUpperInvariant();
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.DecryptorAlert)]
    public static void RpcDecryptorAlert(PlayerControl decryptor)
    {
        if (decryptor.AmOwner && (OptionGroupSingleton<DecryptorOptions>.Instance.AlertImpostors || OptionGroupSingleton<DecryptorOptions>.Instance.AlertNeutrals))
        {
            var notif = Helpers.CreateAndShowNotification(
                $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Decryptor.Notification.ExposedAlert")}</b>",
                Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.DecryptorIcon.LoadAsset());

                notif.AdjustNotification();
                
            Coroutines.Start(MiscUtils.CoFlash(DivaniColors.Decryptor));
        }

        if (PlayerControl.LocalPlayer.IsImpostorAligned() && OptionGroupSingleton<DecryptorOptions>.Instance.AlertImpostors ||
            PlayerControl.LocalPlayer.IsNeutral() && OptionGroupSingleton<DecryptorOptions>.Instance.AlertNeutrals)
        {
            if (!decryptor.HasModifier<EgotistModifier>())
            {
                var notif = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Decryptor.Notification.EvilsAlert")}</b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.DecryptorIcon.LoadAsset());

                    notif.AdjustNotification();
                
                Coroutines.Start(MiscUtils.CoFlash(DivaniColors.Decryptor));
            }
            else
            {
                var notif = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Decryptor.Notification.EvilsAlertEgo").Replace("<icon>", "<sprite name=\"TouMira.Modifier.Alliance.Egotist.Masked\">").Replace("<egotist>", $"{TownOfUsColors.Egotist.ToTextColor()}egotist</color>")}</b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.DecryptorIcon.LoadAsset());

                    notif.AdjustNotification();
                
                Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Egotist));
            }
        }

        if (PlayerControl.LocalPlayer.IsCrewmate() && decryptor.HasModifier<EgotistModifier>())
        {
            var notif = Helpers.CreateAndShowNotification(
                    $"<b>{MiraLocaleManager.Get("DivaniMods.Role.Decryptor.Notification.CrewAlertEgo").Replace("<icon>", "<sprite name=\"TouMira.Modifier.Alliance.Egotist.Masked\">").Replace("<egotist>", $"{TownOfUsColors.Egotist.ToTextColor()}egotist</color>")}</b>",
                    Color.white, new Vector3(0f, 1f, -20f), spr: DivaniAssets.DecryptorIcon.LoadAsset());

                    notif.AdjustNotification();
                
            Coroutines.Start(MiscUtils.CoFlash(TownOfUsColors.Egotist));
        }
    }

    public static void RevealLetter()
    {
        // The decryptor knows their own role, so don't waste a letter on them.
        var alive = PlayerControl.AllPlayerControls
            .Where(p => p != null && p != PlayerControl.LocalPlayer && p.Data is not null && !p.Data.IsDead)
            .ToList();

        if (alive.Count == 0)
            return;

        var candidates = new List<(PlayerControl Player, List<char> Known, List<char> LetterPool)>();
        foreach (var player in alive)
        {
            if (!SpawnRoleNames.TryGetValue(player.PlayerId, out var roleName))
                continue;

            KnownCharacters.TryGetValue(player.PlayerId, out var known);
            known ??= [];

            var letterPool = GetRemainingLetterPool(roleName, known);
            if (letterPool.Count > 0)
                candidates.Add((player, known, letterPool));
        }

        if (candidates.Count == 0)
            return;

        // Shuffle eligible players so each subset is selected uniformly at random.
        for (var i = candidates.Count - 1; i > 0; i--)
        {
            var j = UnityEngine.Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }

        var playersPerLetter = (int)OptionGroupSingleton<DecryptorOptions>.Instance.PlayersPerLetter.Value;

        foreach (var target in candidates.Take(playersPerLetter))
        {
            var letter = target.LetterPool[UnityEngine.Random.Range(0, target.LetterPool.Count)];
            target.Known.Add(letter);
            KnownCharacters[target.Player.PlayerId] = target.Known;
        }

        LettersRevealed++;

        if (LettersRevealed == (int)OptionGroupSingleton<DecryptorOptions>.Instance.LettersForAlert.Value && (OptionGroupSingleton<DecryptorOptions>.Instance.AlertImpostors || OptionGroupSingleton<DecryptorOptions>.Instance.AlertNeutrals))
        {
            RpcDecryptorAlert(PlayerControl.LocalPlayer);
        }
    }

    private static List<char> GetRemainingLetterPool(string roleName, List<char> alreadyRevealed)
    {
        var remaining = roleName.Where(char.IsLetter).ToList();

        foreach (var known in alreadyRevealed)
            remaining.Remove(known); // removes just one copy, not all matching letters

        return remaining;
    }
}