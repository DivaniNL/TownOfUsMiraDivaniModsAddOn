using DivaniMods.Assets;
using DivaniMods.Options;
using DivaniMods.Roles.Neutral.NeutralKilling;
using MiraAPI.Events;
using MiraAPI.Events.Vanilla.Gameplay;
using MiraAPI.Translation;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using Reactor.Utilities;
using System.Collections;
using InnerNet;
using TownOfUs.Modules;
using TownOfUs.Modules.ControlSystem;
using TownOfUs.Networking;
using TownOfUs.Patches.Options;
using TownOfUs.Roles.Impostor;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Modules.Monster;

public static class MonsterState
{
    private static readonly Dictionary<byte, List<byte>> stomachs = [];
    private static readonly Dictionary<byte, byte> eatenBy = [];
    private static readonly Dictionary<byte, NetworkedPlayerInfo> missingStomachVitals = [];
    private static readonly HashSet<byte> pendingDigestSort = [];
    private static readonly HashSet<byte> digestedVictims = [];
    private static IEnumerator? spectateRoutine;

    public static bool IsEaten(byte playerId) => eatenBy.ContainsKey(playerId);

    public static byte? MonsterOf(byte victimId) =>
        eatenBy.TryGetValue(victimId, out var id) ? id : null;

    public static int CountHeldBy(byte MonsterId) =>
        stomachs.TryGetValue(MonsterId, out var list) ? list.Count : 0;

    public static List<byte> GetHeld(byte MonsterId) =>
        stomachs.TryGetValue(MonsterId, out var list) ? list.ToList() : [];

    public static float CooldownFor(byte MonsterId)
    {
        var options = OptionGroupSingleton<MonsterOptions>.Instance;
        var cooldown = options.DevourCooldown + options.DevourCooldownIncreasePerDevour * CountHeldBy(MonsterId);
        return Mathf.Clamp(cooldown, 5f, 120f);
    }

    public static int MaxPerRound()
    {
        var configured = (int)OptionGroupSingleton<MonsterOptions>.Instance.MaxDevouredPerRound;
        return configured <= 0 ? int.MaxValue : configured;
    }

    public static bool HasRoomToEat(byte MonsterId) => CountHeldBy(MonsterId) < MaxPerRound();

    public static void Eat(byte MonsterId, byte victimId)
    {
        var victim = MiscUtils.PlayerById(victimId);
        var Monster = MiscUtils.PlayerById(MonsterId);
        if (victim == null || victim.HasDied()) return;

        if (!stomachs.TryGetValue(MonsterId, out var list))
            stomachs[MonsterId] = list = [];
        list.Add(victimId);
        eatenBy[victimId] = MonsterId;
        if (victim.Data != null && !missingStomachVitals.ContainsKey(victimId))
        {
            missingStomachVitals[victimId] = victim.Data;
            VitalsBodyPatches.AddMissingPlayer(victim.Data);
        }

        BreakControllingEffects(victim);

        victim.moveable = false;
        var collider = victim.GetComponent<Collider2D>();
        if (collider != null) collider.enabled = false;

        if (Monster != null)
        {
            var victimPos = victim.transform.position;
            var localPlayer = PlayerControl.LocalPlayer;

            var options = OptionGroupSingleton<MonsterOptions>.Instance;
            var isVisibleToEveryone = options.DevourAnimVisibleToEveryone;

            var isMonsterOrTarget = localPlayer != null &&
                (localPlayer.PlayerId == Monster.PlayerId || localPlayer.PlayerId == victim.PlayerId);

            if (isMonsterOrTarget)
            {
                var swallowSound = DivaniAssets.MonsterDevourSound?.LoadAsset();
                if (swallowSound != null)
                {
                    SoundManager.Instance.PlaySound(swallowSound, false);
                }
            }

            var canPlayForLocal = isMonsterOrTarget || (isVisibleToEveryone && LocalCanSee(victimPos));

            if (canPlayForLocal)
            {
                try
                {
                    MonsterDevourAnimation.Play(Monster, victim, victimPos, 0.5f, null);
                }
                catch
                {
                    victim.Visible = false;
                    SnapTo(victim, Monster.GetTruePosition());
                }
            }
            else
            {
                victim.Visible = false;
                SnapTo(victim, Monster.GetTruePosition());
            }
        }
        else
        {
            victim.Visible = false;
        }

        if (victim.AmOwner)
        {
            Notify(victim, MiraLocaleManager.Get("DivaniMods.Role.Monster.Notification.Eaten"));
            BeginSpectating(MonsterId);
        }
    }

    public static bool IsDigesting { get; private set; }

    public static List<byte> PendingDigestSortIds() => pendingDigestSort.ToList();

    public static void QueueAllEatenForDigestSort()
    {
        foreach (var victimId in eatenBy.Keys)
        {
            pendingDigestSort.Add(victimId);
            digestedVictims.Add(victimId);
        }
    }

    public static void ClearPendingDigestSort(byte victimId) => pendingDigestSort.Remove(victimId);

    public static bool WasDigestedVictim(byte victimId) => digestedVictims.Contains(victimId);

    public static void ConsumeDigestedVictim(byte victimId) => digestedVictims.Remove(victimId);

    private static void ClearVictimHideState(byte victimId)
    {
        MonsterDevourAnimation.RemoveHidingVictim(victimId);
        if (missingStomachVitals.Remove(victimId, out var playerInfo))
        {
            VitalsBodyPatches.RemoveMissingPlayer(playerInfo);
            if (Minigame.Instance is VitalsMinigame vitals)
            {
                foreach (var panel in vitals.GetComponentsInChildren<VitalsPanel>(true))
                {
                    if (panel == null || panel.PlayerInfo == null || panel.PlayerInfo.PlayerId != playerInfo.PlayerId)
                    {
                        continue;
                    }

                    if (playerInfo.IsDead)
                    {
                        panel.SetDead();
                    }
                    else if (playerInfo.Disconnected)
                    {
                        panel.SetDisconnected();
                    }
                    else
                    {
                        panel.SetAlive();
                    }
                }
            }
        }
    }

    internal static bool ShouldHandleDigest(PlayerControl monster)
    {
        var client = AmongUsClient.Instance;
        return monster.AmOwner || (client != null && client.AmHost && client.GetClient(monster.OwnerId) == null);
    }

    public static void DigestAll(byte MonsterId)
    {
        if (!stomachs.TryGetValue(MonsterId, out var victims)) return;
        var Monster = MiscUtils.PlayerById(MonsterId);
        var localPlayer = PlayerControl.LocalPlayer;
        var shouldPlaySound = false;

        IsDigesting = true;
        try
        {
            foreach (var victimId in victims.ToList())
            {
                var victim = MiscUtils.PlayerById(victimId);
                if (victim != null && !victim.HasDied())
                {
                    if (localPlayer != null &&
                        (localPlayer.PlayerId == MonsterId || localPlayer.PlayerId == victimId))
                    {
                        shouldPlaySound = true;
                    }

                    victim.Visible = false;

                    if (Monster != null)
                    {
                        digestedVictims.Add(victimId);
                        if (ShouldHandleDigest(Monster))
                            Monster.RpcSpecialMurder(victim,true,true,true,false,false,false,false,true,"Monster");
                    }
                    else
                    {
                        victim.Die(DeathReason.Kill, false);
                        victim.Visible = true;
                        victim.moveable = true;
                        var collider = victim.GetComponent<Collider2D>();
                        if (collider != null) collider.enabled = true;
                    }

                    if (victim.AmOwner) EndSpectating();
                }

                pendingDigestSort.Add(victimId);
                ClearVictimHideState(victimId);
                eatenBy.Remove(victimId);
            }
        }
        finally
        {
            IsDigesting = false;
        }

        if (MeetingHud.Instance != null && pendingDigestSort.Count > 0)
        {
            DivaniMods.Patches.MonsterPatches.EnsureDigestSortStarted(MeetingHud.Instance);
        }

        if (shouldPlaySound)
        {
            var swallowSound = DivaniAssets.MonsterDevourSound?.LoadAsset();
            if (swallowSound != null)
            {
                SoundManager.Instance.PlaySound(swallowSound, false);
            }
        }

        stomachs.Remove(MonsterId);
    }

    public static void ReleaseAll(byte MonsterId, Vector2 atPosition)
    {
        if (!stomachs.TryGetValue(MonsterId, out var victims)) return;

        foreach (var victimId in victims.ToList())
        {
            var victim = MiscUtils.PlayerById(victimId);
            if (victim != null && !victim.HasDied())
            {
                victim.Visible = true;
                victim.moveable = true;
                var collider = victim.GetComponent<Collider2D>();
                if (collider != null) collider.enabled = true;

                SnapTo(victim, atPosition);

                if (victim.AmOwner)
                {
                    EndSpectating();
                    Notify(victim,MiraLocaleManager.Get("DivaniMods.Role.Monster.Notification.Released"));
                }
            }

            ClearVictimHideState(victimId);
            pendingDigestSort.Remove(victimId);
            eatenBy.Remove(victimId);
        }

        stomachs.Remove(MonsterId);
    }

    public static void ReleaseOnOtherDeath(byte victimId)
    {
        if (!eatenBy.TryGetValue(victimId, out var MonsterId)) return;

        var victim = MiscUtils.PlayerById(victimId);
        if (victim != null)
        {
            victim.Visible = true;
            victim.moveable = true;
            var collider = victim.GetComponent<Collider2D>();
            if (collider != null) collider.enabled = true;

            if (victim.AmOwner) EndSpectating();
        }

        if (stomachs.TryGetValue(MonsterId, out var list))
            list.Remove(victimId);

        ClearVictimHideState(victimId);
        eatenBy.Remove(victimId);
    }

    public static void ForgetMonster(byte MonsterId)
    {
        if (stomachs.TryGetValue(MonsterId, out var victims))
        {
            foreach (var victimId in victims)
            {
                var victim = MiscUtils.PlayerById(victimId);
                if (victim != null)
                {
                    victim.Visible = true;
                    victim.moveable = true;
                    var collider = victim.GetComponent<Collider2D>();
                    if (collider != null) collider.enabled = true;
                    if (victim.AmOwner) EndSpectating();
                }
                ClearVictimHideState(victimId);
                pendingDigestSort.Remove(victimId);
                eatenBy.Remove(victimId);
            }
        }

        stomachs.Remove(MonsterId);
    }

    public static void ResetAll()
    {
        EndSpectating();

        foreach (var victimId in eatenBy.Keys.ToList())
        {
            var victim = MiscUtils.PlayerById(victimId);
            if (victim != null)
            {
                victim.Visible = true;
                victim.moveable = true;
                var collider = victim.GetComponent<Collider2D>();
                if (collider != null) collider.enabled = true;
            }

            ClearVictimHideState(victimId);
        }

        foreach (var victimId in missingStomachVitals.Keys.ToList())
        {
            ClearVictimHideState(victimId);
        }

        stomachs.Clear();
        eatenBy.Clear();
        pendingDigestSort.Clear();
        digestedVictims.Clear();
        MonsterDevourAnimation.ClearHidingVictims();
    }

    private static void BreakControllingEffects(PlayerControl victim)
    {
        try
        {
            if (ParasiteControlState.IsControlled(victim.PlayerId, out var parasiteId))
            {
                var parasite = MiscUtils.PlayerById(parasiteId);
                if (parasite?.Data?.Role is ParasiteRole)
                    ParasiteRole.RpcParasiteEndControl(parasite, victim, victim.GetTruePosition(),false);
            }
        }
        catch (System.Exception ex)
        {
            DivaniModsPlugin.Instance?.Log.LogWarning($"MonsterState: BreakControllingEffects (parasite on victim) failed: {ex.Message}");
        }

        try
        {
            if (PuppeteerControlState.IsControlled(victim.PlayerId, out var puppeteerId))
            {
                var puppeteer = MiscUtils.PlayerById(puppeteerId);
                if (puppeteer?.Data?.Role is PuppeteerRole)
                    PuppeteerRole.RpcPuppeteerEndControl(puppeteer, victim, victim.GetTruePosition());
            }
        }
        catch (System.Exception ex)
        {
            DivaniModsPlugin.Instance?.Log.LogWarning($"MonsterState: BreakControllingEffects (puppeteer on victim) failed: {ex.Message}");
        }

        try
        {
            if (victim.Data?.Role is ParasiteRole parasiteRole && parasiteRole.Controlled != null)
                ParasiteRole.RpcParasiteEndControl(victim, parasiteRole.Controlled, victim.GetTruePosition(), false);
        }
        catch (System.Exception ex)
        {
            DivaniModsPlugin.Instance?.Log.LogWarning($"MonsterState: BreakControllingEffects (victim parasite) failed: {ex.Message}");
        }

        try
        {
            if (victim.Data?.Role is PuppeteerRole puppeteerRole && puppeteerRole.Controlled != null)
                PuppeteerRole.RpcPuppeteerEndControl(victim, puppeteerRole.Controlled, victim.GetTruePosition());
        }
        catch (System.Exception ex)
        {
            DivaniModsPlugin.Instance?.Log.LogWarning($"MonsterState: BreakControllingEffects (victim puppeteer) failed: {ex.Message}");
        }
    }

    private static void BeginSpectating(byte MonsterId)
    {
        EndSpectating();
        spectateRoutine = CoSpectate(MonsterId);
        Coroutines.Start(spectateRoutine);
    }

    private static void EndSpectating()
    {
        if (spectateRoutine != null)
        {
            Coroutines.Stop(spectateRoutine);
            spectateRoutine = null;
        }

        var local = PlayerControl.LocalPlayer;
        if (local != null && Camera.main != null)
            Camera.main.GetComponent<FollowerCamera>()?.SetTarget(local);
    }

    private static IEnumerator CoSpectate(byte MonsterId)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null) yield break;

        while (AmongUsClient.Instance != null && AmongUsClient.Instance.IsGameStarted && IsEaten(local.PlayerId))
        {
            var Monster = MiscUtils.PlayerById(MonsterId);
            if (Monster != null && !Monster.HasDied() && Camera.main != null)
            {
                var follower = Camera.main.GetComponent<FollowerCamera>();
                if (follower != null && follower.Target != Monster)
                    follower.SetTarget(Monster);
            }

            yield return null;
        }

        if (Camera.main != null)
            Camera.main.GetComponent<FollowerCamera>()?.SetTarget(local);
    }

    private static bool LocalCanSee(Vector2 pos)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null) return false;

        var localPos = local.GetTruePosition();
        var viewDistance = local.lightSource != null ? local.lightSource.ViewDistance : 5f;

        var offset = pos - localPos;
        var dist = offset.magnitude;
        if (dist > viewDistance) return false;

        var dirNorm = dist > 0f ? offset / dist : Vector2.zero;
        return !PhysicsHelpers.AnyNonTriggersBetween(localPos, dirNorm, dist, Constants.ShadowMask);
    }

    private static void SnapTo(PlayerControl player, Vector2 pos)
    {
        player.transform.position = new Vector3(pos.x, pos.y, player.transform.position.z);
        if (player.MyPhysics?.body != null)
        {
            player.MyPhysics.body.position = pos;
            player.MyPhysics.body.velocity = Vector2.zero;
        }
    }

    private static void Notify(PlayerControl player, string message)
    {
        var hex = ColorUtility.ToHtmlStringRGB(DivaniColors.Monster);
        var notification = Helpers.CreateAndShowNotification(
            $"<b><color=#{hex}>{message}</color></b>",
            Color.white,
            new Vector3(0f, 1f, -20f),
            spr: DivaniAssets.MonsterIcon.LoadAsset());
        notification.AdjustNotification();
    }
}