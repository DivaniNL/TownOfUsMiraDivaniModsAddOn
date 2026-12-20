using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Translation;
using MiraAPI.Utilities.Assets;
using DivaniMods.Assets;
using DivaniMods.Buttons.Impostor.ImpostorSupport;
using DivaniMods.Interfaces;
using DivaniMods.Modifiers.Impostor;
using DivaniMods.Options.Roles.Impostor.ImpostorSupport;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;

namespace DivaniMods.Roles.Impostor.ImpostorSupport;

public sealed class BookieRole(IntPtr cppPtr)
    : ImpostorRole(cppPtr), IDivaniRole, IWikiDiscoverable
{
    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Bookie", "Bookie");
    public string LocaleKey => "Bookie";
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Bookie.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Bookie.MedDescription")
        .Replace("[uses]", ((int)OptionGroupSingleton<BookieOptions>.Instance.StartingUses).ToString())
        .Replace("[kills]", ((int)OptionGroupSingleton<BookieOptions>.Instance.KillsPerExtraUse).ToString());
    public string RoleLongDescription => MiraLocaleManager.Get("DivaniMods.Role.Bookie.LongDescription")
        .Replace("[uses]", ((int)OptionGroupSingleton<BookieOptions>.Instance.StartingUses).ToString())
        .Replace("[kills]", ((int)OptionGroupSingleton<BookieOptions>.Instance.KillsPerExtraUse).ToString());
    public Color RoleColor => DivaniColors.Bookie;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;
    public RoleAlignment RoleAlignment => RoleAlignment.ImpostorSupport;
    public bool HasImpostorVision => true;

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities { get; } =
    [
        new(
            MiraLocaleManager.Get("DivaniMods.Role.Bookie.Ability.Roll"),
            MiraLocaleManager.Get("DivaniMods.Role.Bookie.Ability.Roll.Description")
                .Replace("[kills]", ((int)OptionGroupSingleton<BookieOptions>.Instance.KillsPerExtraUse).ToString()),
            DivaniAssets.GambleButton
        )
    ];

    public string GetAdvancedDescription()
    {
        var options = OptionGroupSingleton<BookieOptions>.Instance;
        var cooldown = options.RollCooldown;
        var cooldownText = cooldown > 0f
            ? "\n\n" + MiraLocaleManager.Get("DivaniMods.Role.Bookie.Advanced.Cooldown")
                .Replace("<seconds>", cooldown.ToString("0"))
            : string.Empty;
        var usesText = "\n\n" + MiraLocaleManager.Get("DivaniMods.Role.Bookie.Advanced.StartingUses")
            .Replace("<uses>", ((int)options.StartingUses).ToString());
        var killsText = "\n\n" + MiraLocaleManager.Get("DivaniMods.Role.Bookie.Advanced.KillsPerExtraUse")
            .Replace("<kills>", ((int)options.KillsPerExtraUse).ToString());

        return RoleLongDescription + cooldownText + usesText + killsText + MiscUtils.AppendOptionsText(GetType());
    }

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

        if (player.AmOwner)
        {
            player.AddModifier<BookieUsesModifier>();
        }
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);

        if (targetPlayer.AmOwner)
        {
            foreach (var effect in targetPlayer.GetModifiers<BookieEffectModifier>().ToArray())
            {
                targetPlayer.RemoveModifier(effect);
            }
            if (targetPlayer.TryGetModifier<BookieUsesModifier>(out var uses))
            {
                targetPlayer.RemoveModifier(uses);
            }
        }

        base.Deinitialize(targetPlayer);
    }
}
