using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Networking.Impostor;
using DivaniMods.Options.Roles.Impostor.ImpostorSupport;
using DivaniMods.Roles.Impostor.ImpostorSupport;
using TownOfUs.Assets;
using TownOfUs.Buttons;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Options.Roles.Impostor;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Impostor;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Buttons.Impostor.ImpostorSupport;

public sealed class BookieSupportAbilityButton : TownOfUsRoleButton<BookieRole, MonoBehaviour>
{
    private BookieSupportAbility _displayedAbility;
    private bool _displayedDragging;
    private DeadBody? _cleaningBody;

    public override string Name => GetName(
        GetAbility(PlayerControl.LocalPlayer),
        IsDragging(PlayerControl.LocalPlayer));
    public override BaseKeybind Keybind => Keybinds.TertiaryAction;
    public override ButtonLocation Location => ButtonLocation.BottomLeft;
    public override Color TextOutlineColor => DivaniColors.Bookie;
    public override float Cooldown => GetAbility(PlayerControl.LocalPlayer) switch
    {
        BookieSupportAbility.JanitorClean => Math.Clamp(
            OptionGroupSingleton<JanitorOptions>.Instance.CleanCooldown +
            TownOfUsTargetButton<DeadBody>.MapCooldown,
            5f,
            120f),
        BookieSupportAbility.UndertakerDrag => Math.Clamp(
            OptionGroupSingleton<UndertakerOptions>.Instance.DragCooldown +
            TownOfUsTargetButton<DeadBody>.MapCooldown,
            5f,
            120f),
        _ => 30f
    };
    public override float EffectDuration =>
        GetAbility(PlayerControl.LocalPlayer) == BookieSupportAbility.JanitorClean
            ? OptionGroupSingleton<JanitorOptions>.Instance.CleanDelay + 0.001f
            : 0f;
    public override float InitialCooldown => 0f;
    public override int MaxUses => 0;
    public override bool ZeroIsInfinite => true;
    public override LoadableAsset<Sprite> Sprite => GetSprite(
        GetAbility(PlayerControl.LocalPlayer),
        IsDragging(PlayerControl.LocalPlayer));

    public override bool Enabled(RoleBehaviour? role)
    {
        var ability = role is BookieRole
            ? GetAbility(PlayerControl.LocalPlayer)
            : BookieSupportAbility.None;
        UpdateDisplayedAbility(ability);
        return role is BookieRole && ability != BookieSupportAbility.None;
    }

    public override bool CanUse()
    {
        var player = PlayerControl.LocalPlayer;
        var ability = GetAbility(player);
        return player != null && ability != BookieSupportAbility.None && base.CanUse() &&
               !player.inVent &&
               !Minigame.Instance && !MeetingHud.Instance && !ExileController.Instance &&
               Target != null;
    }

    public override MonoBehaviour? GetTarget()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return null;
        }

        return GetAbility(player) switch
        {
            BookieSupportAbility.JanitorClean => GetNearestBody(player, player.MaxReportDistance),
            BookieSupportAbility.Blackmail =>
                GetPlayerTarget(player, includeImpostors: true, IsValidBlackmailTarget),
            BookieSupportAbility.BootleggerRoleblock => GetPlayerTarget(player, includeImpostors: true),
            BookieSupportAbility.Hypnotize =>
                GetPlayerTarget(player, includeImpostors: false, IsValidHypnotizeTarget),
            BookieSupportAbility.UndertakerDrag => GetDragTarget(player),
            _ => null
        };
    }

    public override bool IsTargetValid(MonoBehaviour? target)
    {
        if (!base.IsTargetValid(target))
        {
            return false;
        }

        return GetAbility(PlayerControl.LocalPlayer) switch
        {
            BookieSupportAbility.JanitorClean or BookieSupportAbility.UndertakerDrag =>
                target is DeadBody body && !body.Reported,
            BookieSupportAbility.Blackmail =>
                target is PlayerControl blackmailTarget && IsValidBlackmailTarget(blackmailTarget),
            BookieSupportAbility.BootleggerRoleblock => target is PlayerControl,
            BookieSupportAbility.Hypnotize =>
                target is PlayerControl hypnotizeTarget && IsValidHypnotizeTarget(hypnotizeTarget),
            _ => false
        };
    }

    public override void ClickHandler()
    {
        var player = PlayerControl.LocalPlayer;
        var isStartingDrag = player != null &&
                            GetAbility(player) == BookieSupportAbility.UndertakerDrag &&
                            !IsDragging(player);
        if (isStartingDrag && Timer > 0f)
        {
            return;
        }

        base.ClickHandler();

        if (isStartingDrag)
        {
            Timer = 0f;
        }
    }

    protected override void OnClick()
    {
        var player = PlayerControl.LocalPlayer;
        if (player == null)
        {
            return;
        }

        switch (GetAbility(player))
        {
            case BookieSupportAbility.JanitorClean when Target is DeadBody body:
                _cleaningBody = body;
                OverrideName(MiraLocaleManager.Get("TownOfUsMira.Role.JanitorCleaning", "Cleaning"));
                break;
            case BookieSupportAbility.Blackmail when Target is PlayerControl blackmailTarget:
                BlackmailerRole.RpcBlackmail(player, blackmailTarget);
                break;
            case BookieSupportAbility.BootleggerRoleblock when Target is PlayerControl roleblockTarget:
                BarkeeperRole.RpcRoleblock(player, roleblockTarget);
                break;
            case BookieSupportAbility.Hypnotize when Target is PlayerControl hypnotizeTarget:
                hypnotizeTarget.RpcAddModifier<HypnotisedModifier>(player);
                break;
            case BookieSupportAbility.UndertakerDrag:
                if (player.TryGetModifier<DragModifier>(out var drag) && drag.DeadBody != null)
                {
                    UndertakerRole.RpcStopDragging(player, drag.DeadBody.transform.position);
                }
                else if (Target is DeadBody dragTarget)
                {
                    UndertakerRole.RpcStartDragging(player, dragTarget.ParentId);
                }
                break;
        }
    }

    public override void OnEffectEnd()
    {
        if (_cleaningBody != null)
        {
            var player = PlayerControl.LocalPlayer;
            if (player != null && HasAbility(player, BookieSupportAbility.JanitorClean))
            {
                BookieSupportAbilityRpc.RpcCleanBody(player, _cleaningBody.ParentId);
            }

            _cleaningBody = null;
            OverrideName(GetName(GetAbility(player), IsDragging(player)));
        }

        base.OnEffectEnd();
    }

    protected override void FixedUpdate(PlayerControl playerControl)
    {
        base.FixedUpdate(playerControl);
        RefreshButton();
    }

    internal static bool HasAbility(PlayerControl player, BookieSupportAbility ability)
    {
        return player.HasModifier<BookieEffectModifier>(effect =>
            effect.Effect == BookieEffect.BorrowedSupportAbility &&
            effect.BorrowedSupportAbility == ability);
    }

    private static BookieSupportAbility GetAbility(PlayerControl? player)
    {
        if (player == null)
        {
            return BookieSupportAbility.None;
        }

        return player.GetModifiers<BookieEffectModifier>()
            .FirstOrDefault(effect => effect.Effect == BookieEffect.BorrowedSupportAbility)
            ?.BorrowedSupportAbility ?? BookieSupportAbility.None;
    }

    private static PlayerControl? GetPlayerTarget(
        PlayerControl player,
        bool includeImpostors,
        Predicate<PlayerControl>? predicate = null)
    {
        return player.GetClosestLivingPlayer(
            includeImpostors,
            player.MaxReportDistance,
            ignoreColliders: false,
            predicate);
    }

    private static DeadBody? GetNearestBody(PlayerControl player, float distance)
    {
        return player.GetNearestDeadBody(distance);
    }

    private static DeadBody? GetDragTarget(PlayerControl player)
    {
        if (player.TryGetModifier<DragModifier>(out var drag))
        {
            return drag.DeadBody;
        }

        return GetNearestBody(player, player.MaxReportDistance / 4f);
    }

    private static bool IsDragging(PlayerControl? player)
    {
        return player != null && player.HasModifier<DragModifier>();
    }

    private static bool IsValidBlackmailTarget(PlayerControl target)
    {
        return !target.HasModifier<BlackmailedModifier>() &&
               !target.HasModifier<BlackmailSparedModifier>();
    }

    private static bool IsValidHypnotizeTarget(PlayerControl target)
    {
        return !target.HasModifier<HypnotisedModifier>();
    }

    private void RefreshButton()
    {
        var player = PlayerControl.LocalPlayer;
        var ability = player != null && player.Data?.Role is BookieRole
            ? GetAbility(player)
            : BookieSupportAbility.None;

        UpdateDisplayedAbility(ability);
        Button?.ToggleVisible(ability != BookieSupportAbility.None);
    }

    private void UpdateDisplayedAbility(BookieSupportAbility ability)
    {
        var isDragging = ability == BookieSupportAbility.UndertakerDrag &&
                         IsDragging(PlayerControl.LocalPlayer);
        var abilityChanged = _displayedAbility != ability;
        if (!abilityChanged && _displayedDragging == isDragging)
        {
            return;
        }

        _displayedAbility = ability;
        _displayedDragging = isDragging;
        if (abilityChanged && ability != BookieSupportAbility.None)
        {
            Timer = 0f;
            EffectActive = false;
            _cleaningBody = null;
        }

        if (Button != null)
        {
            OverrideName(GetName(ability, isDragging));
            OverrideSprite(GetSprite(ability, isDragging).LoadAsset());
        }
    }

    private static string GetName(BookieSupportAbility ability, bool isDragging = false)
    {
        if (ability == BookieSupportAbility.UndertakerDrag && isDragging)
        {
            return MiraLocaleManager.Get("TownOfUsMira.Role.UndertakerDrop", "Drop");
        }

        var key = ability switch
        {
            BookieSupportAbility.JanitorClean => "TownOfUsMira.Role.JanitorClean",
            BookieSupportAbility.Blackmail => "TownOfUsMira.Role.BlackmailerBlackmail",
            BookieSupportAbility.BootleggerRoleblock => "TownOfUsMira.Role.BarkeeperRoleblock",
            BookieSupportAbility.Hypnotize => "TownOfUsMira.Role.HypnotistHypnotize",
            BookieSupportAbility.UndertakerDrag => "TownOfUsMira.Role.UndertakerDrag",
            _ => "DivaniMods.Role.Bookie.Effect.BorrowedSupportAbility"
        };
        return MiraLocaleManager.Get(key, "Ability");
    }

    private static LoadableAsset<Sprite> GetSprite(BookieSupportAbility ability, bool isDragging = false)
    {
        if (ability == BookieSupportAbility.UndertakerDrag && isDragging)
        {
            return TouImpAssets.DropSprite;
        }

        return ability switch
        {
            BookieSupportAbility.JanitorClean => TouImpAssets.CleanButtonSprite,
            BookieSupportAbility.Blackmail => TouImpAssets.BlackmailSprite,
            BookieSupportAbility.BootleggerRoleblock => TouImpAssets.DrinkRoleblockSprite,
            BookieSupportAbility.Hypnotize => TouImpAssets.HypnotiseButtonSprite,
            BookieSupportAbility.UndertakerDrag => TouImpAssets.DragSprite,
            _ => DivaniAssets.BookieIcon
        };
    }
}
