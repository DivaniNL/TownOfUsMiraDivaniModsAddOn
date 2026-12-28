using MiraAPI.Utilities.Assets;
using Reactor.Utilities;
using TMPro;
using UnityEngine;
using DivaniMods;

namespace DivaniMods.Assets;

public static class DivaniAssets
{
    private const string ShortPath = "DivaniMods.Resources";
    private const string IconPath = "DivaniMods.Resources.Icons";

    private static LoadableResourceAsset ResourceAsset(string path, float pixelsPerUnit = 100f) =>
        new(path, typeof(DivaniModsPlugin).Assembly, pixelsPerUnit);

    private static LoadableAudioResourceAsset AudioResourceAsset(string path) =>
        new(path, typeof(DivaniModsPlugin).Assembly);

    public static LoadableAsset<Sprite> PlacePortalButton { get; } = ResourceAsset($"{ShortPath}.PortalUse.png", 100);
    public static LoadableAsset<Sprite> NoteButton { get; } = ResourceAsset($"{ShortPath}.Note.png", 200f);
    public static LoadableAsset<Sprite> ResetButton { get; } = ResourceAsset($"{ShortPath}.ResetButton.png", 100);
    public static LoadableAsset<Sprite> UsePortalButton { get; } = ResourceAsset($"{ShortPath}.PortalUse.png", 100);
    public static LoadableAsset<Sprite> PickpocketButton { get; } = ResourceAsset($"{ShortPath}.PickPocketButton.png");
    public static LoadableAsset<Sprite> ThiefKillButton { get; } = ResourceAsset($"{ShortPath}.ThiefKillButton.png");
    public static LoadableAsset<Sprite> ThiefVentButton { get; } = ResourceAsset($"{ShortPath}.ThiefVentButton.png");
    public static LoadableAsset<Sprite> MonsterVentButton { get; } = ResourceAsset($"{ShortPath}.MonsterVentButton.png");
    public static LoadableAsset<Sprite> PlagueDoctorVentButton { get; } = ResourceAsset($"{ShortPath}.PDVent.png");
    public static LoadableAsset<Sprite> FragVentButton { get; } = ResourceAsset($"{ShortPath}.FragVentButton.png");
    public static LoadableAsset<Sprite> FragGiveButton { get; } = ResourceAsset($"{ShortPath}.FragGive.png");
    public static LoadableAsset<Sprite> FragPassButton { get; } = ResourceAsset($"{ShortPath}.FragPass.png");
    public static LoadableAsset<Sprite> DeadlockLockdownButton { get; } = ResourceAsset($"{ShortPath}.DeadlockLockdown.png");
    public static LoadableAsset<Sprite> SentinelPlaceBeaconButton { get; } = ResourceAsset($"{ShortPath}.BeaconPlace.png");
    public static LoadableAsset<Sprite> SentinelDisableMapIcon { get; } = ResourceAsset($"{ShortPath}.SentinelDisable.png");
    public static LoadableAsset<Sprite> SentinelDisableOverlay { get; } = ResourceAsset($"{ShortPath}.SentinelDisabledOverlay.png");
    public static LoadableAsset<Sprite> SentinelDisableButton { get; } = ResourceAsset($"{ShortPath}.SentinelDisableButton.png");
    public static LoadableAsset<Sprite> DomesmithPlaceDomeButton { get; } = ResourceAsset($"{ShortPath}.DomesmithPlaceDome.png");
    public static LoadableAsset<Sprite> PlagueDoctorInfectButton { get; } = ResourceAsset($"{ShortPath}.PlagueDoctorInfect.png");
    public static LoadableAsset<Sprite> SproutCollectButton { get; } = ResourceAsset($"{ShortPath}.Collect.png", 100);
    public static LoadableAsset<Sprite> MosquitoStingButton { get; } = ResourceAsset($"{ShortPath}.MosquitoSting.png");
    public static LoadableAsset<Sprite> MosquitoObjectSprite { get; } = ResourceAsset($"{ShortPath}.MosquitoObject.png", 200);
    public static LoadableAsset<Sprite> DuelistDuelButton { get; } = ResourceAsset($"{ShortPath}.DuelistDuel.png");
    public static LoadableAsset<Sprite> DuelStrikeButton { get; } = ResourceAsset($"{ShortPath}.DuelStrikeButton.png");
    public static LoadableAsset<Sprite> ShuffleButton { get; } = ResourceAsset($"{ShortPath}.ShuffleButton.png", 100);
    public static LoadableAsset<Sprite> UavButton { get; } = ResourceAsset($"{ShortPath}.UAVAirMap.png", 100);
    public static LoadableAsset<Sprite> TacticalInsertionButton { get; } = ResourceAsset($"{ShortPath}.TacticalInsertionButton.png", 100);
    public static LoadableAsset<Sprite> TacInsertSpawnSprite { get; } = ResourceAsset($"{ShortPath}.TacticalInsertionNonHover.png", 100);
    public static LoadableAsset<Sprite> CupidMatchmakeButton { get; } = ResourceAsset($"{ShortPath}.CupidMatchmake.png");
    public static LoadableAsset<Sprite> CupidProtectButton { get; } = ResourceAsset($"{ShortPath}.CupidProtect.png");
    public static LoadableAsset<Sprite> CupidProtectOneButton { get; } = ResourceAsset($"{ShortPath}.CupidProtectOne.png");
    public static LoadableAsset<Sprite> CupidProtectTwoButton { get; } = ResourceAsset($"{ShortPath}.CupidProtectTwo.png");
    public static LoadableAsset<Sprite> MageChangeSpellButton { get; } = ResourceAsset($"{ShortPath}.MageChangeSpell.png");
    public static LoadableAsset<Sprite> MageShockShieldButton { get; } = ResourceAsset($"{ShortPath}.MageShockShield.png");
    public static LoadableAsset<Sprite> GambleButton { get; } = ResourceAsset($"{ShortPath}.GambleButton.png");
    public static LoadableAsset<Sprite> MageEnergizeButton { get; } = ResourceAsset($"{ShortPath}.MageEnergize.png");
    public static LoadableAsset<Sprite> MageIllusionButton { get; } = ResourceAsset($"{ShortPath}.MageIllusion.png");
    public static LoadableAsset<Sprite> MoleDigButton { get; } = ResourceAsset($"{ShortPath}.MoleDigButton.png");
    public static LoadableAsset<Sprite> MoleVentButton { get; } = ResourceAsset($"{ShortPath}.MoleVentButton.png");
    public static LoadableAsset<Sprite> MinerVentSprite { get; } = ResourceAsset($"{ShortPath}.MinerVent.png", 100);
    public static LoadableAsset<Sprite> TelecomTransmissionButton { get; } = ResourceAsset($"{ShortPath}.TelecomTransmission.png");
    public static LoadableAsset<Sprite> TelecomTransmissionMeeting { get; } = ResourceAsset($"{ShortPath}.TelecomTransmissionMeeting.png", 300f);
    public static LoadableAsset<Sprite> TelecomChatIdle { get; } = ResourceAsset($"{ShortPath}.TelecomChatIdle.png");
    public static LoadableAsset<Sprite> TelecomChatHover { get; } = ResourceAsset($"{ShortPath}.TelecomChatHover.png");
    public static LoadableAsset<Sprite> TelecomChatOpen { get; } = ResourceAsset($"{ShortPath}.TelecomChatOpen.png");
    public static LoadableAsset<Sprite> TelecomChatBubble { get; } = ResourceAsset($"{ShortPath}.ChatTelecomBubble.png");
    public static LoadableAsset<Sprite> VengefulSoulRevengeButton { get; } = ResourceAsset($"{ShortPath}.VengefulSoulRevenge.png");
    public static LoadableAsset<Sprite> ChameleonVent { get; } = ResourceAsset($"{ShortPath}.ChameleonVent.png");
    public static LoadableAsset<Sprite> RitualistRitual { get; } = ResourceAsset($"{ShortPath}.RitualistRitual.png");

    public static LoadableAsset<Sprite> ThiefIcon { get; } = ResourceAsset($"{IconPath}.Thief.png", 200);
    public static LoadableAsset<Sprite> DeathnoteIcon { get; } = ResourceAsset($"{IconPath}.Deathnote.png", 200);
    public static LoadableAsset<Sprite> DeadlockIcon { get; } = ResourceAsset($"{IconPath}.Deadlock.png", 200);
    public static LoadableAsset<Sprite> PortalmakerIcon { get; } = ResourceAsset($"{IconPath}.PortalMaker.png", 200);
    public static LoadableAsset<Sprite> FragIcon { get; } = ResourceAsset($"{IconPath}.Frag.png", 200);
    public static LoadableAsset<Sprite> WorkhorseIcon { get; } = ResourceAsset($"{IconPath}.Workhorse.png", 200);
    public static LoadableAsset<Sprite> PlagueDoctorIcon { get; } = ResourceAsset($"{IconPath}.PlagueDoctor.png", 200);
    public static LoadableAsset<Sprite> InnocentIcon { get; } = ResourceAsset($"{IconPath}.Innocent.png", 200);
    public static LoadableAsset<Sprite> OpportunistIcon { get; } = ResourceAsset($"{IconPath}.Opportunist.png", 200);
    public static LoadableAsset<Sprite> RecruiterIcon { get; } = ResourceAsset($"{IconPath}.Recruiter.png");
    public static LoadableAsset<Sprite> RecruitIcon { get; } = ResourceAsset($"{IconPath}.Recruit.png", 200);
    public static LoadableAsset<Sprite> SentinelIcon { get; } = ResourceAsset($"{IconPath}.Sentinel.png", 200);
    public static LoadableAsset<Sprite> DomesmithIcon { get; } = ResourceAsset($"{IconPath}.Domesmith.png", 200);
    public static LoadableAsset<Sprite> SummonerIcon { get; } = ResourceAsset($"{IconPath}.Summoner.png", 200);
    public static LoadableAsset<Sprite> RevenantIcon { get; } = ResourceAsset($"{IconPath}.Revenant.png", 200);
    public static LoadableAsset<Sprite> MosquitoIcon { get; } = ResourceAsset($"{IconPath}.Mosquito.png", 200);
    public static LoadableAsset<Sprite> DuelistIcon { get; } = ResourceAsset($"{IconPath}.Duellist.png", 200);
    public static LoadableAsset<Sprite> ClockstopperIcon { get; } = ResourceAsset($"{IconPath}.Clockstopper.png", 200);
    public static LoadableAsset<Sprite> RetributionistIcon { get; } = ResourceAsset($"{IconPath}.Retributionist.png", 200);
    public static LoadableAsset<Sprite> CupidIcon { get; } = ResourceAsset($"{IconPath}.Cupid.png", 200);
    public static LoadableAsset<Sprite> MentorIcon { get; } = ResourceAsset($"{IconPath}.Mentor.png", 200);
    public static LoadableAsset<Sprite> MageIcon { get; } = ResourceAsset($"{IconPath}.Mage.png", 200);
    public static LoadableAsset<Sprite> WatcherIcon { get; } = ResourceAsset($"{IconPath}.Watcher.png", 200);
    public static LoadableAsset<Sprite> MonsterIcon { get; } = ResourceAsset($"{IconPath}.Monster.png", 200);
    public static LoadableAsset<Sprite> MoleIcon { get; } = ResourceAsset($"{IconPath}.Mole.png", 200);
    public static LoadableAsset<Sprite> TelecomIcon { get; } = ResourceAsset($"{IconPath}.Telecom.png", 200);
    public static LoadableAsset<Sprite> ChameleonIcon { get; } = ResourceAsset($"{IconPath}.Chameleon.png", 200);
    public static LoadableAsset<Sprite> DecryptorIcon { get; } = ResourceAsset($"{IconPath}.Decryptor.png", 200);
    public static LoadableAsset<Sprite> InspectorIcon { get; } = ResourceAsset($"{IconPath}.Inspector.png", 200);
    public static LoadableAsset<Sprite> DiplomatIcon { get; } = ResourceAsset($"{IconPath}.Diplomat.png", 200);
    public static LoadableAsset<Sprite> DisruptorIcon { get; } = ResourceAsset($"{IconPath}.Disruptor.png", 200);
    public static LoadableAsset<Sprite> RitualistIcon { get; } = ResourceAsset($"{IconPath}.Ritualist.png", 200);
    public static LoadableAsset<Sprite> MonsterDevourButton { get; } = ResourceAsset($"{ShortPath}.MonsterDevour.png");

    public static LoadableAsset<Sprite> WatcherWatchButton { get; } = ResourceAsset($"{ShortPath}.WatcherWatch.png");
    public static LoadableAsset<Sprite> WatcherKillButton { get; } = ResourceAsset($"{ShortPath}.WatcherKillButton.png");
    public static LoadableAsset<Sprite> WatcherVentButton { get; } = ResourceAsset($"{ShortPath}.WatcherVentButton.png");
    public static LoadableAsset<Sprite> WatcherGreenLight { get; } = ResourceAsset($"{ShortPath}.WatcherGreenLight.png", 200);
    public static LoadableAsset<Sprite> WatcherRedLight { get; } = ResourceAsset($"{ShortPath}.WatcherRedLight.png", 200);

    public static LoadableAsset<Sprite> MementoIcon { get; } = ResourceAsset($"{IconPath}.Memento.png", 200);
    public static LoadableAsset<Sprite> BlindspotIcon { get; } = ResourceAsset($"{IconPath}.Blindspot.png", 200);
    public static LoadableAsset<Sprite> FragileIcon { get; } = ResourceAsset($"{IconPath}.Fragile.png", 200);
    public static LoadableAsset<Sprite> ShuffleIcon { get; } = ResourceAsset($"{IconPath}.Shuffle.png", 200);
    public static LoadableAsset<Sprite> BookieIcon { get; } = ResourceAsset($"{ShortPath}.Bookie.png", 200);
    public static LoadableAsset<Sprite> MisvoteIcon { get; } = ResourceAsset($"{IconPath}.Misvote.png", 200);
    public static LoadableAsset<Sprite> SniperIcon { get; } = ResourceAsset($"{IconPath}.Sniper.png", 200);
    public static LoadableAsset<Sprite> BearTrapIcon { get; } = ResourceAsset($"{IconPath}.Beartrap.png", 200);
    public static LoadableAsset<Sprite> SkilledIcon { get; } = ResourceAsset($"{IconPath}.Skilled.png", 200);
    public static LoadableAsset<Sprite> StrongIcon { get; } = ResourceAsset($"{IconPath}.Strong.png", 200);
    public static LoadableAsset<Sprite> BloodyIcon { get; } = ResourceAsset($"{IconPath}.Bloody.png", 200);
    public static LoadableAsset<Sprite> RuthlessIcon { get; } = ResourceAsset($"{IconPath}.Ruthless.png", 200);
    public static LoadableAsset<Sprite> NullifiedIcon { get; } = ResourceAsset($"{IconPath}.Nullified.png", 200);
    public static LoadableAsset<Sprite> SproutIcon { get; } = ResourceAsset($"{IconPath}.Sprout.png", 200);
    public static LoadableAsset<Sprite> BetrayerIcon { get; } = ResourceAsset($"{IconPath}.Betrayer.png", 200);
    public static LoadableAsset<Sprite> CunctatorIcon { get; } = ResourceAsset($"{IconPath}.Cunctator.png", 200);
    public static LoadableAsset<Sprite> IncompetentIcon { get; } = ResourceAsset($"{IconPath}.Incompetent.png", 200);
    public static LoadableAsset<Sprite> ArmoredIcon { get; } = ResourceAsset($"{IconPath}.Armored.png", 200);
    public static LoadableAsset<Sprite> UavIcon { get; } = ResourceAsset($"{IconPath}.UAV.png", 200);
    public static LoadableAsset<Sprite> TacticalInsertionIcon { get; } = ResourceAsset($"{IconPath}.TacticalInsertion.png", 200);
    public static LoadableAsset<Sprite> MentorTaughtIcon { get; } = ResourceAsset($"{ShortPath}.MentorTaught.png", 200);

    public static LoadableAsset<AudioClip> FragileBreak { get; } = AudioResourceAsset($"{ShortPath}.FragileBreak.wav");
    public static LoadableAsset<AudioClip> PlagueDoctorIntroSound { get; } = AudioResourceAsset($"{ShortPath}.PlagueDoctorIntro.wav");
    public static LoadableAsset<AudioClip> InfectSound { get; } = AudioResourceAsset($"{ShortPath}.InfectSound.wav");
    public static LoadableAsset<AudioClip> ThiefIntroSound { get; } = AudioResourceAsset($"{ShortPath}.ThiefIntro.wav");
    public static LoadableAsset<AudioClip> PortalMakerIntroSound { get; } = AudioResourceAsset($"{ShortPath}.PortalMakerIntro.wav");
    public static LoadableAsset<AudioClip> DeadlockIntroSound { get; } = AudioResourceAsset($"{ShortPath}.DeadlockIntro.wav");
    public static LoadableAsset<AudioClip> PlacePortalSound { get; } = AudioResourceAsset($"{ShortPath}.PlacePortalSound.wav");
    public static LoadableAsset<AudioClip> FragHeartbeat { get; } = AudioResourceAsset($"{ShortPath}.FragHeartbeat.wav");
    public static LoadableAsset<AudioClip> FragIntroSound { get; } = AudioResourceAsset($"{ShortPath}.FragIntro.wav");
    public static LoadableAsset<AudioClip> FragGiveSound { get; } = AudioResourceAsset($"{ShortPath}.FragGive.wav");
    public static LoadableAsset<AudioClip> BearTrapActivateSound { get; } = AudioResourceAsset($"{ShortPath}.BearTrapActivate.wav");
    public static LoadableAsset<AudioClip> OpportunistIntroSound { get; } = AudioResourceAsset($"{ShortPath}.OpportunistIntro.wav");
    public static LoadableAsset<AudioClip> CatIntroSound { get; } = AudioResourceAsset($"{ShortPath}.CatIntro.wav");
    public static LoadableAsset<AudioClip> DomesmithIntroSound { get; } = AudioResourceAsset($"{ShortPath}.DomesmithIntro.wav");
    public static LoadableAsset<AudioClip> SummonerIntroSound { get; } = AudioResourceAsset($"{ShortPath}.SummonerIntro.wav");
    public static LoadableAsset<AudioClip> SentinelIntroSound { get; } = AudioResourceAsset($"{ShortPath}.SentinelIntro.wav");
    public static LoadableAsset<AudioClip> RecruiterIntroSound { get; } = AudioResourceAsset($"{ShortPath}.RecruiterIntro.wav");
    public static LoadableAsset<AudioClip> MosquitoIntroSound { get; } = AudioResourceAsset($"{ShortPath}.MosquitoIntro.wav");
    public static LoadableAsset<AudioClip> CunctatorIntroSound { get; } = AudioResourceAsset($"{ShortPath}.CunctatorIntro.wav");
    public static LoadableAsset<AudioClip> MosquitoSwatSound { get; } = AudioResourceAsset($"{ShortPath}.MosquitoSwat.wav");
    public static LoadableAsset<AudioClip> InnocentIntroSound { get; } = AudioResourceAsset($"{ShortPath}.InnocentIntro.wav");
    public static LoadableAsset<AudioClip> DuelistIntroSound { get; } = AudioResourceAsset($"{ShortPath}.DuelistIntro.wav");
    public static LoadableAsset<AudioClip> ClockstopperIntroSound { get; } = AudioResourceAsset($"{ShortPath}.ClockstopperIntro.wav");
    public static LoadableAsset<AudioClip> RetributionistIntroSound { get; } = AudioResourceAsset($"{ShortPath}.RetributionistIntro.wav");
    public static LoadableAsset<AudioClip> UavFriendlySound { get; } = AudioResourceAsset($"{ShortPath}.UAVFriendly.wav");
    public static LoadableAsset<AudioClip> UavEnemySound { get; } = AudioResourceAsset($"{ShortPath}.UAVEnemy.wav");
    public static LoadableAsset<AudioClip> UavEndSound { get; } = AudioResourceAsset($"{ShortPath}.UAVEnd.wav");
    public static LoadableAsset<AudioClip> CupidIntroSound { get; } = AudioResourceAsset($"{ShortPath}.CupidIntro.wav");
    public static LoadableAsset<AudioClip> MentorIntroSound { get; } = AudioResourceAsset($"{ShortPath}.MentorIntro.wav");
    public static LoadableAsset<AudioClip> WatcherIntroSound { get; } = AudioResourceAsset($"{ShortPath}.WatcherIntro.wav");
    public static LoadableAsset<AudioClip> WatcherGoSound { get; } = AudioResourceAsset($"{ShortPath}.WatcherGo.wav");
    public static LoadableAsset<AudioClip> WatcherStopSound { get; } = AudioResourceAsset($"{ShortPath}.WatcherStop.wav");
    public static LoadableAsset<AudioClip> WatcherShootSound { get; } = AudioResourceAsset($"{ShortPath}.WatcherShoot.wav");
    public static LoadableAsset<AudioClip> MageIntroSound { get; } = AudioResourceAsset($"{ShortPath}.MageIntro.wav");
    public static LoadableAsset<AudioClip> TacInsertHoverSound { get; } = AudioResourceAsset($"{ShortPath}.TacInsertHover.wav");
    public static LoadableAsset<AudioClip> TacInsertPlaceSound { get; } = AudioResourceAsset($"{ShortPath}.TacInsertPlace.wav");
    public static LoadableAsset<AudioClip> TelecomIntroSound { get; } = AudioResourceAsset($"{ShortPath}.TelecomIntro.wav");
    public static LoadableAsset<AudioClip> WorkhorseIntroSound { get; } = AudioResourceAsset($"{ShortPath}.WorkhorseIntro.wav");
    public static LoadableAsset<AudioClip> TelecomTransmissionSound { get; } = AudioResourceAsset($"{ShortPath}.TelecomTransmiss.wav");
    public static LoadableAsset<AudioClip> TelecomMessageSound { get; } = AudioResourceAsset($"{ShortPath}.TelecomMessageSound.wav");
    public static LoadableAsset<AudioClip> MonsterDevourSound { get; } = AudioResourceAsset($"{ShortPath}.MonsterSwallowSound.wav");
    public static LoadableAsset<AudioClip> MonsterIntroSound { get; } = AudioResourceAsset($"{ShortPath}.MonsterIntro.wav");
    public static LoadableAsset<AudioClip> InspectorPublish { get; } = AudioResourceAsset($"{ShortPath}.InspectorPublish.wav");
    public static LoadableAsset<AudioClip> RitualistRit { get; } = AudioResourceAsset($"{ShortPath}.RitualistRitual.wav");
    public static LoadableAsset<AudioClip> DiplomatIntro { get; } = AudioResourceAsset($"{ShortPath}.DiplomatIntro.wav");

    public static LoadableAsset<AudioClip> DutchDoorOpen { get; } = AudioResourceAsset($"{ShortPath}.DoorOpen.wav");
    public static LoadableAsset<AudioClip> DutchDoorClose { get; } = AudioResourceAsset($"{ShortPath}.DoorClose.wav");

    public static LoadableAsset<Sprite> PortalSprite { get; } = ResourceAsset($"{ShortPath}.PortalSprite.png", 200);
    public static LoadableAsset<Sprite> RetributionistBanner { get; } =
        ResourceAsset($"{ShortPath}.OptionBanners.RetributionistBanner.png");
    public static LoadableAsset<Sprite> BeaconSprite { get; } = ResourceAsset($"{ShortPath}.BeaconAsset.png", 550);

    public static LoadableAsset<Sprite> MentorTeachButton { get; } = ResourceAsset($"{ShortPath}.MentorTeachButton.png", 440f);
    public static LoadableAsset<Sprite> MentorTaughtMeeting { get; } = ResourceAsset($"{ShortPath}.MentorTaught.png", 440f);

    public const string MentorTaughtTmpName = "DivaniMod.Modifier.Crewmate.MentorTaught";
    public static string MentorTaughtSpriteTag => $"<sprite name=\"{MentorTaughtTmpName}\">";
    private static TMP_SpriteAsset? _mentorTaughtTmp;
    public static TMP_SpriteAsset MentorTaughtTmp => _mentorTaughtTmp ??= TmpSpriteUtils.CreateSpriteAsset(MentorTaughtIcon.LoadAsset(), MentorTaughtTmpName, 1.45f);

    public static LoadableAsset<Sprite> RecruitMeetingCrewmate { get; } = ResourceAsset($"{ShortPath}.RecruitMeetingCrewmate.png", 440f);
    public static LoadableAsset<Sprite> RecruitMeetingImpostor { get; } = ResourceAsset($"{ShortPath}.RecruitMeetingImpostor.png", 440f);
    public static LoadableAsset<Sprite> SummonerMeetingActive { get; } = ResourceAsset($"{ShortPath}.SummonerMeetingActive.png", 440f);
    public static LoadableAsset<Sprite> SummonerMeetingInactive { get; } = ResourceAsset($"{ShortPath}.SummonerMeetingInactive.png", 440f);
    public static LoadableAsset<Sprite> ObfuscateActive { get; } = ResourceAsset($"{ShortPath}.ObfuscateActive.png", 300f);
    public static LoadableAsset<Sprite> ObfuscateInactive { get; } = ResourceAsset($"{ShortPath}.ObfuscateDisabled.png", 300f);
    public static LoadableAsset<Sprite> InspectorInspect { get; } = ResourceAsset($"{ShortPath}.InspectorInspect.png", 300f);
    public static LoadableAsset<Sprite> DiplomatManipulate { get; } = ResourceAsset($"{ShortPath}.DiplomatManipulate.png", 300f);
    public static LoadableAsset<Sprite> RitualistEliminate { get; } = ResourceAsset($"{ShortPath}.RitualistEliminate.png", 300f);
    public static LoadableAsset<Sprite> InspectorPublishButton { get; } = ResourceAsset($"{ShortPath}.InspectorPublish.png", 300f);
    public static LoadableAsset<Sprite> InspectorForgeButton { get; } = ResourceAsset($"{ShortPath}.InspectorForge.png", 300f);

    public static LoadableAsset<Sprite> RitualistPlayerSprite { get; } = ResourceAsset($"{ShortPath}.RitualistPlayer.png");

    public static readonly AssetBundle Bundle = AssetBundleManager.Load("divanimods-bundle");
    public static LoadableBundleAsset<GameObject> PortalPrefab { get; } = new("Portal.prefab", Bundle);
    public static LoadableBundleAsset<GameObject> ShockShieldPrefab { get; } = new("shockshieldprefab.prefab", Bundle);
    public static LoadableBundleAsset<AnimationClip> FlareHover { get; } = new("FlareHover.anim", Bundle);
    public static LoadableBundleAsset<AnimationClip> MonsterDevourAnim { get; } = new("MonsterEat.anim", Bundle);

    public static LoadableAsset<Sprite> ModNewsLogo { get; } = ResourceAsset($"{ShortPath}.Banners.DivaniModNewsLogo.png", 220f);
    public static LoadableAsset<Sprite> LocalSettingsTabIcon { get; } = ResourceAsset($"{ShortPath}.Banners.DivaniModNewsLogo.png", 66f);

    public static LoadableAsset<Sprite> ThiefBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.ThiefBanner.png");
    public static LoadableAsset<Sprite> ClockstopperBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.ClockstopperBanner.png");
    public static LoadableAsset<Sprite> CunctatorBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.CunctatorBanner.png");
    public static LoadableAsset<Sprite> CupidBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.CupidBanner.png");
    public static LoadableAsset<Sprite> DeadlockBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.DeadlockBanner.png");
    public static LoadableAsset<Sprite> DomesmithBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.DomesmithBanner.png");
    public static LoadableAsset<Sprite> DuelistBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.DuelistBanner.png");
    public static LoadableAsset<Sprite> FragBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.FragBanner.png");
    public static LoadableAsset<Sprite> InnocentBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.InnocentBanner.png");
    public static LoadableAsset<Sprite> MosquitoBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.MosquitoBanner.png");
    public static LoadableAsset<Sprite> PortalmakerBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.PortalmakerBanner.png");
    public static LoadableAsset<Sprite> SentinelBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.SentinelBanner.png");
    public static LoadableAsset<Sprite> SummonerBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.SummonerBanner.png");
    public static LoadableAsset<Sprite> MageBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.MageBanner.png");
    public static LoadableAsset<Sprite> ChameleonBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.ChameleonBanner.png");
    public static LoadableAsset<Sprite> DecryptorBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.DecryptorBanner.png");
    public static LoadableAsset<Sprite> InspectorBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.InspectorBanner.png");
    public static LoadableAsset<Sprite> DisruptorBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.DisruptorBanner.png");
    public static LoadableAsset<Sprite> DiplomatBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.DiplomatBanner.png");
    public static LoadableAsset<Sprite> RitualistBanner { get; } = ResourceAsset($"{ShortPath}.OptionBanners.RitualistBanner.png");
}
