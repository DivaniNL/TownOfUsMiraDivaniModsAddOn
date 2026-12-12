using System.Collections.Generic;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using DivaniMods.Buttons.Impostor.ImpostorSupport;
using TMPro;
using TownOfUs.Options.Modifiers.Assailant;
using TownOfUs.Utilities.Appearances;
using UnityEngine;

namespace DivaniMods.Modifiers.Impostor;

public enum BookieEffect : ushort
{
    Vision,
    LowerCooldown,
    Colorblind,
    ReducedVision,
    Drunk,
    ShuffledNames,
    MoreCooldown,
}

public sealed class BookieEffectModifier(BookieEffect effect) : BaseModifier
{
    private readonly Dictionary<byte, (string Name, string Colorblind, bool NameActive, bool ColorblindActive)> _nameSnapshots = new();
    private readonly Dictionary<byte, (string Name, string Colorblind)> _shuffledLabels = new();

    public BookieEffect Effect { get; } = effect;
    public override string ModifierName => "Bookie Effect";
    public override bool HideOnUi => true;

    public override void OnActivate()
    {
        if (!Player.AmOwner || Effect is not (BookieEffect.Colorblind or BookieEffect.ShuffledNames))
        {
            return;
        }

        var players = GetOtherPlayers();
        CaptureNameLabels(players);

        if (Effect == BookieEffect.ShuffledNames)
        {
            CreateShuffledLabels(players);
        }
    }

    public override void FixedUpdate()
    {
        if (!Player.AmOwner)
        {
            return;
        }

        if (Effect == BookieEffect.LowerCooldown)
        {
            var multiplier = OptionGroupSingleton<OverclockerOptions>.Instance.OverclockMultiplier.Value - 1f;
            foreach (var button in CustomButtonManager.Buttons)
            {
                if (!button.EffectActive && !button.TimerPaused && button is not BookieRollButton)
                {
                    button.DecreaseTimer(Time.deltaTime * multiplier);
                }
            }

            Player.killTimer -= Time.deltaTime * multiplier;
        }
        else if (Effect == BookieEffect.MoreCooldown)
        {
            var multiplier = OptionGroupSingleton<OverclockerOptions>.Instance.UnderclockMultiplier.Value;
            foreach (var button in CustomButtonManager.Buttons)
            {
                if (!button.EffectActive && !button.TimerPaused && button is not BookieRollButton && button.Timer > 0f)
                {
                    button.IncreaseTimer(Time.deltaTime * multiplier);
                }
            }

            if (Player.killTimer > 0f)
            {
                Player.killTimer += Time.deltaTime * multiplier;
            }
        }
        else if (Effect == BookieEffect.Colorblind)
        {
            SetNamesVisible(false);
        }
        else if (Effect == BookieEffect.ShuffledNames)
        {
            ApplyShuffledLabels();
        }
    }

    public override void OnMeetingStart()
    {
        RemoveSelf();
    }

    public override void OnDeath(DeathReason reason)
    {
        RemoveSelf();
    }

    public override void OnDeactivate()
    {
        RestoreNameLabels();
    }

    private List<PlayerControl> GetOtherPlayers()
    {
        return PlayerControl.AllPlayerControls.ToArray()
            .Where(player => player && player.PlayerId != Player.PlayerId && player.Data != null &&
                             !player.Data.Disconnected)
            .ToList();
    }

    private void CaptureNameLabels(IEnumerable<PlayerControl> players)
    {
        foreach (var player in players)
        {
            var nameText = player.cosmetics?.nameText;
            var colorblindText = player.cosmetics?.colorBlindText;
            if (nameText == null || colorblindText == null)
            {
                continue;
            }

            _nameSnapshots[player.PlayerId] = (
                nameText.text,
                colorblindText.text,
                nameText.gameObject.activeSelf,
                colorblindText.gameObject.activeSelf);
        }
    }

    private void CreateShuffledLabels(IReadOnlyList<PlayerControl> players)
    {
        if (players.Count < 2)
        {
            return;
        }

        var offset = UnityEngine.Random.Range(1, players.Count);
        for (var i = 0; i < players.Count; i++)
        {
            var targetId = players[i].PlayerId;
            var sourceId = players[(i + offset) % players.Count].PlayerId;
            if (_nameSnapshots.TryGetValue(sourceId, out var source))
            {
                _shuffledLabels[targetId] = (source.Name, source.Colorblind);
            }
        }
    }

    private void SetNamesVisible(bool visible)
    {
        foreach (var player in GetOtherPlayers())
        {
            if (player.cosmetics?.nameText != null)
            {
                player.cosmetics.nameText.gameObject.SetActive(visible);
            }

            if (player.cosmetics?.colorBlindText != null)
            {
                player.cosmetics.colorBlindText.gameObject.SetActive(visible);
            }
        }
    }

    private void ApplyShuffledLabels()
    {
        foreach (var player in GetOtherPlayers())
        {
            if (!_shuffledLabels.TryGetValue(player.PlayerId, out var labels) ||
                player.cosmetics?.nameText == null || player.cosmetics.colorBlindText == null)
            {
                continue;
            }

            player.cosmetics.nameText.text = labels.Name;
            player.cosmetics.colorBlindText.text = labels.Colorblind;
        }
    }

    private void RestoreNameLabels()
    {
        if (!Player.AmOwner)
        {
            return;
        }

        foreach (var player in PlayerControl.AllPlayerControls.ToArray())
        {
            if (!player || !_nameSnapshots.TryGetValue(player.PlayerId, out var snapshot) ||
                player.cosmetics?.nameText == null || player.cosmetics.colorBlindText == null)
            {
                continue;
            }

            player.cosmetics.nameText.text = snapshot.Name;
            player.cosmetics.colorBlindText.text = snapshot.Colorblind;
            player.cosmetics.nameText.gameObject.SetActive(snapshot.NameActive);
            player.cosmetics.colorBlindText.gameObject.SetActive(snapshot.ColorblindActive);

            if (player.GetAppearanceType() is TownOfUsAppearances.Swooper or TownOfUsAppearances.Camouflage)
            {
                player.cosmetics.nameText.gameObject.SetActive(false);
                player.cosmetics.colorBlindText.gameObject.SetActive(false);
            }
        }
    }
}
