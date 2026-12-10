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

namespace DivaniMods.Roles.Crewmate.CrewmateInvestigative;

#pragma warning disable CA1001
public sealed class ChameleonRole(IntPtr cppPtr) : CrewmateRole(cppPtr), IDivaniRole, IWikiDiscoverable, IDoomable
#pragma warning restore CA1001
{
    public Color RoleColor => DivaniColors.Chameleon;
    public ModdedRoleTeams Team => ModdedRoleTeams.Crewmate;
    public RoleAlignment RoleAlignment => RoleAlignment.CrewmateInvestigative;

    public string RoleName => MiraLocaleManager.Get("DivaniMods.Role.Chameleon", "Chameleon");
    public string RoleDescription => MiraLocaleManager.Get("DivaniMods.Role.Chameleon.Description");
    public string RoleMedDescription => MiraLocaleManager.Get("DivaniMods.Role.Chameleon.MedDescription");
    public string RoleLongDescription => MiraLocaleManager.Get("DivaniMods.Role.Chameleon.LongDescription");

    public DoomableType DoomHintType => DoomableType.Perception;

    public string GetAdvancedDescription() =>
        MiraLocaleManager.Get("DivaniMods.Role.Chameleon.AdvancedDescription") +
        MiscUtils.AppendOptionsText(GetType());

    [HideFromIl2Cpp]
    public List<CustomButtonWikiDescription> Abilities
    {
        get
        {
            return
            [
                new(MiraLocaleManager.Get("DivaniMods.Role.Chameleon.Ability.Camouflage"),
                    MiraLocaleManager.Get("DivaniMods.Role.Chameleon.Ability.Camouflage.Description"),
                    TouCrewAssets.CrewSwoopSprite)
            ];
        }
    }

    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(DivaniAssets.ChameleonIcon.LoadAsset(), "DivaniMod.Role.Crewmate.Chameleon", 1.45f),
        Icon = DivaniAssets.ChameleonIcon,
        IntroSound = TouAudio.DetectiveIntroSound,
        GetsVentData = OptionGroupSingleton<ChameleonOptions>.Instance.CanVent.Value,
        OptionsScreenshot = DivaniAssets.ChameleonBanner,
    };

    public override void Initialize(PlayerControl player)
    {
        RoleBehaviourStubs.Initialize(this, player);
        if (Player.AmOwner)
        {
            CustomButtonSingleton<FakeVentButton>.Instance.Show = false;
        }
    }

    public override void Deinitialize(PlayerControl targetPlayer)
    {
        RoleBehaviourStubs.Deinitialize(this, targetPlayer);
        if (Player.AmOwner)
        {
            CustomButtonSingleton<FakeVentButton>.Instance.Show = true;
        }
    }
}