using MiraAPI.Utilities.Assets;
using TownOfUs.Assets;

namespace DivaniMods.Achievements;

public sealed record DivaniAchievementSpec(
    string Key,
    string NameKey,
    string DescriptionKey,
    LoadableAsset<Sprite> Icon,
    LoadableAsset<Sprite> RoleIcon,
    string RoleName,
    string Tab,
    bool DeferToastToGameEnd = false);

public static class DivaniAchievements
{
    public static readonly DivaniAchievementSpec TimeOut = new(
        "divani.time_out",
        "DivaniMods.Achievement.TimeOut.Name",
        "DivaniMods.Achievement.TimeOut.Description",
        DivaniAssets.ResetButton,
        DivaniAssets.ClockstopperIcon,
        "Time Lord",
        "Crewmate");

    public static readonly DivaniAchievementSpec CrackedTheCode = new(
        "divani.cracked_the_code",
        "DivaniMods.Achievement.CrackedTheCode.Name",
        "DivaniMods.Achievement.CrackedTheCode.Description",
        DivaniAssets.ObfuscateActive,
        DivaniAssets.DecryptorIcon,
        "Decryptor",
        "Crewmate");

    public static readonly DivaniAchievementSpec NotUnderMyRoof = new(
        "divani.not_under_my_roof",
        "DivaniMods.Achievement.NotUnderMyRoof.Name",
        "DivaniMods.Achievement.NotUnderMyRoof.Description",
        DivaniAssets.DomesmithPlaceDomeButton,
        DivaniAssets.DomesmithIcon,
        "Domesmith",
        "Crewmate");

    public static readonly DivaniAchievementSpec UndergroundRailroad = new(
        "divani.underground_railroad",
        "DivaniMods.Achievement.UndergroundRailroad.Name",
        "DivaniMods.Achievement.UndergroundRailroad.Description",
        DivaniAssets.MoleDigButton,
        DivaniAssets.MoleIcon,
        "Mole",
        "Crewmate");

    public static readonly DivaniAchievementSpec WrongTurn = new(
        "divani.wrong_turn",
        "DivaniMods.Achievement.WrongTurn.Name",
        "DivaniMods.Achievement.WrongTurn.Description",
        DivaniAssets.UsePortalButton,
        DivaniAssets.PortalmakerIcon,
        "Portalmaker",
        "Crewmate",
        DeferToastToGameEnd: true);

    public static readonly DivaniAchievementSpec WrongNumber = new(
        "divani.wrong_number",
        "DivaniMods.Achievement.WrongNumber.Name",
        "DivaniMods.Achievement.WrongNumber.Description",
        DivaniAssets.TelecomTransmissionButton,
        DivaniAssets.TelecomIcon,
        "Telecom",
        "Crewmate",
        DeferToastToGameEnd: true);

    public static readonly DivaniAchievementSpec BreadCrumbs = new(
        "divani.bread_crumbs",
        "DivaniMods.Achievement.BreadCrumbs.Name",
        "DivaniMods.Achievement.BreadCrumbs.Description",
        DivaniAssets.SentinelPlaceBeaconButton,
        DivaniAssets.SentinelIcon,
        "Sentinel",
        "Crewmate");

    public static readonly DivaniAchievementSpec EmployeeOfTheMonth = new(
        "divani.employee_of_the_month",
        "DivaniMods.Achievement.EmployeeOfTheMonth.Name",
        "DivaniMods.Achievement.EmployeeOfTheMonth.Description",
        DivaniAssets.SkilledIcon,
        DivaniAssets.WorkhorseIcon,
        "Workhorse",
        "Crewmate");

    public static readonly DivaniAchievementSpec Jackpot = new(
        "divani.jackpot",
        "DivaniMods.Achievement.Jackpot.Name",
        "DivaniMods.Achievement.Jackpot.Description",
        DivaniAssets.GambleButton,
        DivaniAssets.BookieIcon,
        "Bookie",
        "Impostor");

    public static readonly DivaniAchievementSpec FinalPage = new(
        "divani.final_page",
        "DivaniMods.Achievement.FinalPage.Name",
        "DivaniMods.Achievement.FinalPage.Description",
        DivaniAssets.NoteButton,
        DivaniAssets.DeathnoteIcon,
        "Deathnote",
        "Impostor");

    public static readonly DivaniAchievementSpec ThisIsFine = new(
        "divani.this_is_fine",
        "DivaniMods.Achievement.ThisIsFine.Name",
        "DivaniMods.Achievement.ThisIsFine.Description",
        DivaniAssets.DeadlockLockdownButton,
        DivaniAssets.DisruptorIcon,
        "Disruptor",
        "Impostor");

    public static readonly DivaniAchievementSpec Summoner = new(
        "divani.summoner",
        "DivaniMods.Achievement.Summoner.Name",
        "DivaniMods.Achievement.Summoner.Description",
        DivaniAssets.SummonerMeetingActive,
        DivaniAssets.SummonerIcon,
        "Summoner",
        "Impostor");

    public static readonly DivaniAchievementSpec Cupid = new(
        "divani.cupid",
        "DivaniMods.Achievement.Cupid.Name",
        "DivaniMods.Achievement.Cupid.Description",
        DivaniAssets.CupidMatchmakeButton,
        DivaniAssets.CupidIcon,
        "Cupid",
        "Neutral");

    public static readonly DivaniAchievementSpec Duelist = new(
        "divani.duelist",
        "DivaniMods.Achievement.Duelist.Name",
        "DivaniMods.Achievement.Duelist.Description",
        DivaniAssets.DuelistDuelButton,
        DivaniAssets.DuelistIcon,
        "Duelist",
        "Neutral");

    public static readonly DivaniAchievementSpec HotPotato = new(
        "divani.hot_potato",
        "DivaniMods.Achievement.HotPotato.Name",
        "DivaniMods.Achievement.HotPotato.Description",
        DivaniAssets.FragPassButton,
        DivaniAssets.FragIcon,
        "Frag",
        "Neutral");

    public static readonly DivaniAchievementSpec Indigestion = new(
        "divani.indigestion",
        "DivaniMods.Achievement.Indigestion.Name",
        "DivaniMods.Achievement.Indigestion.Description",
        DivaniAssets.MonsterDevourButton,
        DivaniAssets.MonsterIcon,
        "Monster",
        "Neutral");

    public static readonly DivaniAchievementSpec WhoMe = new(
        "divani.who_me",
        "DivaniMods.Achievement.WhoMe.Name",
        "DivaniMods.Achievement.WhoMe.Description",
        TouNeutAssets.JesterHauntSprite,
        DivaniAssets.InnocentIcon,
        "Innocent",
        "Neutral");

    public static readonly DivaniAchievementSpec HeartThief = new(
        "divani.heart_thief",
        "DivaniMods.Achievement.HeartThief.Name",
        "DivaniMods.Achievement.HeartThief.Description",
        DivaniAssets.PickpocketButton,
        DivaniAssets.ThiefIcon,
        "Thief",
        "Neutral");

    public static readonly DivaniAchievementSpec RedMeansStop = new(
        "divani.red_means_stop",
        "DivaniMods.Achievement.RedMeansStop.Name",
        "DivaniMods.Achievement.RedMeansStop.Description",
        DivaniAssets.WatcherRedLight,
        DivaniAssets.WatcherIcon,
        "Watcher",
        "Neutral");

    public static readonly IReadOnlyList<DivaniAchievementSpec> All = new[]
    {
        TimeOut,
        CrackedTheCode,
        NotUnderMyRoof,
        UndergroundRailroad,
        WrongTurn,
        WrongNumber,
        BreadCrumbs,
        EmployeeOfTheMonth,
        Jackpot,
        FinalPage,
        ThisIsFine,
        Summoner,
        Cupid,
        Duelist,
        HotPotato,
        Indigestion,
        WhoMe,
        HeartThief,
        RedMeansStop,
    };
}
