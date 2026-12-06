using DivaniMods.Assets;
using DivaniMods.Networking.Impostor.ImpostorKilling;
using DivaniMods.Options.Roles.Impostor.ImpostorKilling;
using DivaniMods.Roles.Impostor.ImpostorKilling;
using TownOfUs.Buttons;
using TownOfUs.Utilities;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Neutral;
using UnityEngine;

namespace DivaniMods.Buttons.Impostor.ImpostorKilling;

public sealed class DeathnoteButton : TownOfUsRoleButton<DeathnoteRole, PlayerControl>
{
    private readonly HashSet<byte> _notedPlayers = [];

    public static DeathnoteButton? Instance { get; private set; }

    public override float Distance => 1.5f;
    public override string Name => MiraLocaleManager.Get("DivaniMods.Role.Deathnote.Ability.Note", "Note");
    public override float Cooldown => OptionGroupSingleton<DeathnoteOptions>.Instance.NoteCooldown;
    public override float EffectDuration => OptionGroupSingleton<DeathnoteOptions>.Instance.NoteDuration;
    public override int MaxUses => (int)OptionGroupSingleton<DeathnoteOptions>.Instance.MaxNotes;
    public override LoadableAsset<Sprite> Sprite => DivaniAssets.NoteButton;
    public override ButtonLocation Location { get; set; } = ButtonLocation.BottomRight;
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;

    public override bool Enabled(RoleBehaviour? role)
    {
        Instance = this;
        return role is DeathnoteRole;
    }

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer?.GetClosestPlayer(true, Distance);
    }

    public override bool IsTargetValid(PlayerControl? target)
    {
        var localPlayer = PlayerControl.LocalPlayer;
        return target?.Data is { Disconnected: false } &&
               localPlayer != null &&
               target.PlayerId != localPlayer.PlayerId &&
               !_notedPlayers.Contains(target.PlayerId);
    }

    public override void SetOutline(bool active)
    {
        Target?.cosmetics.SetOutline(active, new Il2CppSystem.Nullable<Color>(TownOfUsColors.Impostor));
    }

    public override bool CanUse()
    {
        if (!base.CanUse())
            return false;

        var player = PlayerControl.LocalPlayer;
        if (player == null || player.Data?.IsDead == true)
            return false;

        if (MaxUses > 0 && _notedPlayers.Count >= MaxUses)
            return false;

        return true;
    }

    public override void ClickHandler()
    {
        if (!CanClick() || PlayerControl.LocalPlayer.HasModifier<GlitchHackedModifier>() ||
            PlayerControl.LocalPlayer.GetModifiers<DisabledModifier>().Any(x => !x.CanUseAbilities))
        {
            return;
        }

        OnClick();
    }

    protected override void OnClick()
    {
        if (!CanClick() || PlayerControl.LocalPlayer.HasModifier<GlitchHackedModifier>() ||
            PlayerControl.LocalPlayer.GetModifiers<DisabledModifier>().Any(x => !x.CanUseAbilities))
        {
            return;
        }

        var target = Target;
        if (target == null || !IsTargetValid(target))
            return;

        AddNote(target.PlayerId);

        var colorHex = ColorUtility.ToHtmlStringRGB(TownOfUsColors.Impostor);
        MiraAPI.Utilities.Helpers.CreateAndShowNotification(
            $"<b><color=#{colorHex}>{MiraLocaleManager.Get("DivaniMods.Role.Deathnote.Notification.Noted", target.Data.PlayerName)}</color></b>",
            Color.white,
            new Vector3(0f, 1f, -20f),
            spr: DivaniAssets.DeathnoteIcon.LoadAsset());

        DeathnoteRpc.RpcNotePlayer(PlayerControl.LocalPlayer, target.PlayerId);

        if (HasEffect)
        {
            EffectActive = true;
            Timer = EffectDuration;
        }
    }

    public override void OnEffectEnd()
    {
        if (EffectDuration > 0 && _notedPlayers.Count > 0)
        {
            var player = PlayerControl.LocalPlayer;
            if (player != null && player.AmOwner)
            {
                DeathnoteRpc.RpcClearNotes(player);
            }
        }

        base.OnEffectEnd();
    }

    public void ClearNotes()
    {
        _notedPlayers.Clear();
        UsesLeft = MaxUses;
    }

    public void AddNote(byte playerId)
    {
        if (MaxUses > 0 && _notedPlayers.Count >= MaxUses)
        {
            return;
        }

        if (_notedPlayers.Add(playerId))
        {
            UsesLeft = Mathf.Max(0, MaxUses - _notedPlayers.Count);
        }
    }

    public IReadOnlySet<byte> NotedPlayers => _notedPlayers;

    public bool IsNoted(byte playerId) => _notedPlayers.Contains(playerId);
}