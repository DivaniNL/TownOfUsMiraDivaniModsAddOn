using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Hud;
using MiraAPI.Modifiers;
using MiraAPI.Patches.Stubs;
using MiraAPI.Roles;
using MiraAPI.Translation;
using Reactor.Networking.Attributes;
using DivaniMods.Assets;
using DivaniMods.Buttons.Crewmate.CrewmatePower;
using DivaniMods.Modules;
using DivaniMods.Options.Roles.Crewmate.CrewmatePower;
using DivaniMods.Interfaces;
using TownOfUs.Modifiers.Game.Alliance;
using TownOfUs.Modules.Wiki;
using TownOfUs.Roles;
using TownOfUs.Utilities;
using UnityEngine;
using TownOfUs.Extensions;

namespace DivaniMods.Roles.Crewmate.CrewmatePower;

public enum MageSpell
{
    ShockShield,
    Energize,
    Illusion,
}

public sealed class MageRole(IntPtr cppPtr)
    : CrewmateRole(cppPtr), IDivaniRole, IWikiDiscoverable, IDoomable
{
    public static readonly Color MageColor = new Color32(0x15, 0x86, 0xA2, 255);
    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Mage", "Mage");
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Mage.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Mage.MedDescription");

    public string RoleLongDescription
    {
        get
        {
            if (Player == null)
            {
                return MiraLocaleManager.Get("DivaniMods.Role.Mage.LongDescription");
            }

            if (Player.HasModifier<CrewpostorModifier>())
            {
                return MiraLocaleManager.Get("DivaniMods.Role.Mage.LongDescription.Crewpostor");
            }

            if (Player.HasModifier<EgotistModifier>())
            {
                return MiraLocaleManager.Get("DivaniMods.Role.Mage.LongDescription.Egotist");
            }

            return MiraLocaleManager.Get("DivaniMods.Role.Mage.LongDescription");
        }
    }

    public Color RoleColor => MageRole.MageColor;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmatePower;

    public override bool IsAffectedByComms => false;

    public DoomableType DoomHintType => DoomableType.Trickster;

    public string GetAdvancedDescription() =>
        MiraLocaleManager.Get("DivaniMods.Role.Mage.AdvancedDescription") +
        MiscUtils.AppendOptionsText(GetType());

    [HideFromIl2Cpp] public List<CustomButtonWikiDescription> Abilities { get; } =
    [
        new(
            MiraLocaleManager.Get("DivaniMods.Role.Mage.Ability.ShockShield"),
            MiraLocaleManager.Get("DivaniMods.Role.Mage.Ability.ShockShield.Description"),
            DivaniAssets.MageShockShieldButton
        ),
        new(
            MiraLocaleManager.Get("DivaniMods.Role.Mage.Ability.Energize"),
            MiraLocaleManager.Get("DivaniMods.Role.Mage.Ability.Energize.Description"),
            DivaniAssets.MageEnergizeButton
        ),
        new(
            MiraLocaleManager.Get("DivaniMods.Role.Mage.Ability.Illusion"),
            MiraLocaleManager.Get("DivaniMods.Role.Mage.Ability.Illusion.Description"),
            DivaniAssets.MageIllusionButton
        )
    ];

    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = MiraAPI.Utilities.Assets.TmpSpriteUtils.CreateSpriteAsset(DivaniAssets.MageIcon.LoadAsset(), "DivaniMod.Role.Crewmate.Mage", 1.45f),
        Icon = DivaniAssets.MageIcon,
        IntroSound = DivaniAssets.MageIntroSound,
        OptionsScreenshot = DivaniAssets.MageBanner,
        MaxRoleCount = 1,
    };

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);

        if (!Player.AmOwner)
        {
            return;
        }

        var spells = CustomButtonSingleton<MageSpellButton>.Instance;
        var opts = OptionGroupSingleton<MageOptions>.Instance;
        spells.ShockShieldUsesLeft = (int)opts.MaxShockShieldUses == 0 ? -1 : (int)opts.MaxShockShieldUses;
        spells.EnergizeUsesLeft = (int)opts.MaxEnergizeUses == 0 ? -1 : (int)opts.MaxEnergizeUses;
        spells.IllusionUsesLeft = (int)opts.MaxIllusionUses == 0 ? -1 : (int)opts.MaxIllusionUses;

        spells.OverrideName(MageSpellButton.SpellNames[(int)spells.CurrentSpell]);
    }

    public void LobbyStart()
    {
        var spells = CustomButtonSingleton<MageSpellButton>.Instance;
        spells.CurrentSpell = MageSpell.ShockShield;
        spells.ShockShieldUsesLeft = -2;
        spells.EnergizeUsesLeft = -2;
        spells.IllusionUsesLeft = -2;
    }

    [MethodRpc((uint)DivaniRpcCalls.MageEnergize)]
    public static void RpcEnergize(PlayerControl mage, PlayerControl target)
    {
        if (LobbyBehaviour.Instance)
        {
            MiscUtils.RunAnticheatWarning(mage);
            return;
        }
        if (mage == null || target == null)
        {
            return;
        }
        if (mage.AmOwner)
        {
            var colorHex = ColorUtility.ToHtmlStringRGB(MageRole.MageColor);
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                $"<b><color=#{colorHex}>Energized {target.Data?.PlayerName}</color></b>",
                Color.white,
                new Vector3(0f, 1f, -20f),
                spr: DivaniAssets.MageIcon.LoadAsset());
        }

        if (target.AmOwner)
        {
            var opts = OptionGroupSingleton<MageOptions>.Instance;
            var mageIsEgotist = mage.HasModifier<EgotistModifier>();
            var mageWantsCrewDead = mage.HasModifier<CrewpostorModifier>() || mageIsEgotist;
            var targetWantsCrewDead = target.HasModifier<CrewpostorModifier>() || target.HasModifier<EgotistModifier>();
            bool isBuff;
            if (target.IsCrewmate() && !targetWantsCrewDead)
            {
                isBuff = !mageWantsCrewDead;
            }
            else if (target.IsImpostor() || targetWantsCrewDead)
            {
                isBuff = mageWantsCrewDead;
            }
            else if ((target.Data?.Role as ITownOfUsRole)?.RoleAlignment == RoleAlignment.NeutralBenign)
            {
                var mode = (EnergizeNeutralBenignMode)opts.EnergizeNeutralBenign.Value;
                if (mode == EnergizeNeutralBenignMode.None)
                {
                    return;
                }
                isBuff = mode == EnergizeNeutralBenignMode.Buff;
            }
            else
            {
                isBuff = mageIsEgotist;
            }

            if ((EnergizeTiming)opts.EnergizeApplyTiming.Value == EnergizeTiming.AfterDelay)
            {
                MageEnergize.ApplyAfterDelay(target, isBuff, opts.EnergizeDelay);
            }
            else
            {
                MageEnergize.QueuePending(isBuff);
            }
        }
    }

    [MethodRpc((uint)DivaniRpcCalls.MageShockShieldAttacked)]
    public static void RpcShockShieldAttacked(PlayerControl mage, PlayerControl source, PlayerControl shielded)
    {
        if (LobbyBehaviour.Instance)
        {
            MiscUtils.RunAnticheatWarning(mage);
            return;
        }

        if (mage != null && mage.AmOwner)
        {
            var targetName = shielded?.Data?.PlayerName ?? "your target";
            var colorHex = ColorUtility.ToHtmlStringRGB(MageRole.MageColor);
            MiraAPI.Utilities.Helpers.CreateAndShowNotification(
                $"<b><color=#{colorHex}>Your Shock Shield on {targetName} struck an attacker!</color></b>",
                Color.white,
                new Vector3(0f, 1f, -20f),
                spr: DivaniAssets.MageIcon.LoadAsset());
        }
    }
}