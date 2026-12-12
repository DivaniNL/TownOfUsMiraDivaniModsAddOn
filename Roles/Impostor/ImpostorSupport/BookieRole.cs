using System;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Buttons.Impostor.ImpostorSupport;
using DivaniMods.Interfaces;
using DivaniMods.Modifiers.Impostor;
using TownOfUs.Assets;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Roles.Impostor.ImpostorSupport;

public sealed class BookieRole(IntPtr cppPtr)
    : ImpostorRole(cppPtr), IDivaniRole, IWikiDiscoverable
{
    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Bookie", "Bookie");
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Bookie.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Bookie.MedDescription");
    public string RoleLongDescription => MiraLocaleManager.Get("DivaniMods.Role.Bookie.LongDescription");
    public Color RoleColor => DivaniColors.Bookie;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;
    public RoleAlignment RoleAlignment => RoleAlignment.ImpostorSupport;
    public bool HasImpostorVision => true;

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities { get; } =
    [
        new(
            MiraLocaleManager.Get("DivaniMods.Role.Bookie.Ability.Roll"),
            MiraLocaleManager.Get("DivaniMods.Role.Bookie.Ability.Roll.Description"),
            DivaniAssets.ShuffleButton
        )
    ];

    public string GetAdvancedDescription() => RoleLongDescription;

    public CustomRoleConfiguration Configuration => new(this)
    {
        Icon = DivaniAssets.BookieIcon,
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(DivaniAssets.BookieIcon.LoadAsset(), "DivaniMods.Role.Impostor.Bookie", 1.45f),
        MaxRoleCount = 1,
        UseVanillaKillButton = true,
    };

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        if (targetPlayer.AmOwner && targetPlayer.TryGetModifier<BookieEffectModifier>(out var effect))
        {
            targetPlayer.RemoveModifier(effect);
        }

        base.Deinitialize(targetPlayer);
    }
}
