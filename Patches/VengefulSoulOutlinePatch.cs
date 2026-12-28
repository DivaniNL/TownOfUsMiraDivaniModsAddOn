using System.Collections.Generic;
using HarmonyLib;
using MiraAPI.GameOptions;
using MiraAPI.Utilities;
using Reactor.Utilities.Extensions;
using DivaniMods.Events.Crewmate.CrewmateKilling;
using DivaniMods.Options;
using DivaniMods.Roles.Crewmate.CrewmateAfterlife;
using DivaniMods.Roles.Crewmate.CrewmateKilling;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Patches;

[HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
internal static class VengefulSoulOutlinePatch
{
    private static readonly Dictionary<byte, float> HiddenAlphas = new();
    private static readonly HashSet<byte> CurrentSouls = new();
    private static readonly List<byte> HiddenAlphaPlayerIds = new();
    private static ArrowBehaviour? _killerArrow;

    private static void ClearKillerArrow()
    {
        if (_killerArrow != null && _killerArrow.gameObject != null)
        {
            _killerArrow.gameObject.Destroy();
        }

        _killerArrow = null;
    }

    [HarmonyPostfix]
    public static void Postfix()
    {
        if (AmongUsClient.Instance == null || LobbyBehaviour.Instance != null || ShipStatus.Instance == null)
        {
            ClearKillerArrow();
            HiddenAlphas.Clear();
            return;
        }

        UpdateKillerArrow();

        if (VengefulSoulRole.ActiveCount == 0)
        {
            HiddenAlphas.Clear();
            return;
        }

        if (PlayerControl.AllPlayerControls == null)
        {
            return;
        }

        CurrentSouls.Clear();
        foreach (var pc in PlayerControl.AllPlayerControls)
        {
            if (pc == null || pc.Data == null || pc.Data.Role is not VengefulSoulRole soul)
            {
                continue;
            }

            CurrentSouls.Add(pc.PlayerId);
            var body = pc.cosmetics?.currentBodySprite?.BodySprite;
            if (body == null)
            {
                continue;
            }

            if (!soul.GhostActive)
            {
                body.SetOutline(null);
                RestoreAlpha(pc.PlayerId, body);
                continue;
            }

            if (!ShouldLocalSee(pc))
            {
                body.SetOutline(null);
                var hidden = body.color;
                if (hidden.a > 0f)
                {
                    HiddenAlphas.TryAdd(pc.PlayerId, hidden.a);
                }

                body.color = new Color(hidden.r, hidden.g, hidden.b, 0f);
                continue;
            }

            var alpha = RestoreAlpha(pc.PlayerId, body);
            if (pc.AmOwner)
            {
                pc.Visible = true;
                alpha = 0.75f;
            }

            body.SetOutline(Palette.CrewmateBlue);

            var c = body.color;
            body.color = new Color(Palette.CrewmateBlue.r, Palette.CrewmateBlue.g, Palette.CrewmateBlue.b, alpha);

            var mat = body.material;
            if (mat != null && mat.HasProperty("_OutlineWidth"))
            {
                mat.SetFloat("_OutlineWidth", 0.2f);
            }
        }

        HiddenAlphaPlayerIds.Clear();
        HiddenAlphaPlayerIds.AddRange(HiddenAlphas.Keys);
        foreach (var playerId in HiddenAlphaPlayerIds)
        {
            if (!CurrentSouls.Contains(playerId))
            {
                HiddenAlphas.Remove(playerId);
            }
        }
    }

    private static void UpdateKillerArrow()
    {
        var local = PlayerControl.LocalPlayer;
        PlayerControl? soul = null;
        if (local != null && PlayerControl.AllPlayerControls != null && !local.HasDied() &&
            OptionGroupSingleton<RetributionistOptions>.Instance.KillerSeesArrow)
        {
            foreach (var player in PlayerControl.AllPlayerControls)
            {
                if (player != null && player.Data != null &&
                    player.Data.Role is VengefulSoulRole { GhostActive: true } &&
                    RetributionistManager.TryGetKiller(player.PlayerId, out var killer) &&
                    killer != null && killer.PlayerId == local.PlayerId)
                {
                    soul = player;
                    break;
                }
            }
        }

        if (soul == null)
        {
            ClearKillerArrow();
            return;
        }

        if (_killerArrow == null)
        {
            _killerArrow = MiscUtils.CreateArrow(soul.transform, RetributionistRole.RetributionistColor);
        }

        if (_killerArrow != null)
        {
            _killerArrow.target = soul.transform.position;
        }
    }

    private static float RestoreAlpha(byte playerId, SpriteRenderer body)
    {
        var current = body.color;
        var alpha = HiddenAlphas.Remove(playerId, out var hiddenAlpha)
            ? hiddenAlpha
            : current.a > 0f ? current.a : 1f;

        body.color = new Color(current.r, current.g, current.b, alpha);
        return alpha;
    }

    private static bool ShouldLocalSee(PlayerControl soul)
    {
        var local = PlayerControl.LocalPlayer;
        if (local == null || local.PlayerId == soul.PlayerId || local.DiedOtherRound())
        {
            return true;
        }

        return OptionGroupSingleton<RetributionistOptions>.Instance.SoulVisibleTo switch
        {
            VengefulSoulVisibility.Evil => local.IsImpostorAligned() || local.IsNeutral(),
            VengefulSoulVisibility.Killer =>
                RetributionistManager.TryGetKiller(soul.PlayerId, out var killer) && killer != null &&
                killer.PlayerId == local.PlayerId,
            _ => true
        };
    }
}
