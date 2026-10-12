using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record FantasyDefenseGameProjection
{
    /// <summary>
    /// A 9 digit unique code identifying the game that this record corresponds to. The GameID is composed of Season; SeasonType; Week and HomeTeam. Note: This value will be NULL for bye weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameKey")]
    public string? GameKey { get; init; }

    /// <summary>
    /// The type of season that this player corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=All-Star)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The NFL season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The NFL week of the game (regular season: 1 to 18; preseason: 0 to 4; postseason: 1 to 4). Note: seasons after 2021 will have only 3 preseason weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

    /// <summary>
    /// The date and time of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Date")]
    public string? Date { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the opponent team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Opponent")]
    public string? Opponent { get; init; }

    /// <summary>
    /// Total points allowed by the team during the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsAllowed")]
    public double? PointsAllowed { get; init; }

    /// <summary>
    /// Total defensive and special teams touchdowns scored by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TouchdownsScored")]
    public double? TouchdownsScored { get; init; }

    /// <summary>
    /// Total defensive solo (unassisted) tackles by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoloTackles")]
    public double? SoloTackles { get; init; }

    /// <summary>
    /// Total defensive assisted tackles by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistedTackles")]
    public double? AssistedTackles { get; init; }

    /// <summary>
    /// Total defensive sacks by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacks")]
    public double? Sacks { get; init; }

    /// <summary>
    /// Total defensive sack yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SackYards")]
    public double? SackYards { get; init; }

    /// <summary>
    /// Total passes defended by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassesDefended")]
    public double? PassesDefended { get; init; }

    /// <summary>
    /// Total fumbles forced on defense by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesForced")]
    public double? FumblesForced { get; init; }

    /// <summary>
    /// Total defensive fumble recoveries by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesRecovered")]
    public double? FumblesRecovered { get; init; }

    /// <summary>
    /// Total fumble return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnYards")]
    public double? FumbleReturnYards { get; init; }

    /// <summary>
    /// Total fumble return touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnTouchdowns")]
    public double? FumbleReturnTouchdowns { get; init; }

    /// <summary>
    /// Total defensive interceptions by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interceptions")]
    public double? Interceptions { get; init; }

    /// <summary>
    /// Total defensive interception return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnYards")]
    public double? InterceptionReturnYards { get; init; }

    /// <summary>
    /// Total defensive interception return touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnTouchdowns")]
    public double? InterceptionReturnTouchdowns { get; init; }

    /// <summary>
    /// Total blocked kicks by team in the game. Note: BlockedKicks include Field Goals and Punts but NOT Extra Points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKicks")]
    public double? BlockedKicks { get; init; }

    /// <summary>
    /// Total defensive safeties scored by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Safeties")]
    public double? Safeties { get; init; }

    /// <summary>
    /// Total punt returns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturns")]
    public double? PuntReturns { get; init; }

    /// <summary>
    /// Total punt return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYards")]
    public double? PuntReturnYards { get; init; }

    /// <summary>
    /// Total punt return touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnTouchdowns")]
    public double? PuntReturnTouchdowns { get; init; }

    /// <summary>
    /// The longest punt return by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnLong")]
    public double? PuntReturnLong { get; init; }

    /// <summary>
    /// Total kickoff returns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturns")]
    public double? KickReturns { get; init; }

    /// <summary>
    /// Total kickoff return yards by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYards")]
    public double? KickReturnYards { get; init; }

    /// <summary>
    /// Total kickoff return touchdowns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnTouchdowns")]
    public double? KickReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest kick return by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnLong")]
    public double? KickReturnLong { get; init; }

    /// <summary>
    /// Total blocked kick recovery return touchdowns for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnTouchdowns")]
    public double? BlockedKickReturnTouchdowns { get; init; }

    /// <summary>
    /// Total field goal return touchdowns by the team in the game. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnTouchdowns")]
    public double? FieldGoalReturnTouchdowns { get; init; }

    /// <summary>
    /// Fantasy points allowed to opposing offensive players in the season. Note: positions include: QB; RB; WR; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsAllowed")]
    public double? FantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points allowed to opposing quarterbacks by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackFantasyPointsAllowed")]
    public double? QuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total fantasy points allowed to opposing running backs by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunningbackFantasyPointsAllowed")]
    public double? RunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points allowed to opposing wide receivers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WideReceiverFantasyPointsAllowed")]
    public double? WideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points allowed to opposing tight ends by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TightEndFantasyPointsAllowed")]
    public double? TightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points allowed to opponent kickers by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickerFantasyPointsAllowed")]
    public double? KickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total blocked kick recovery return yards for the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnYards")]
    public double? BlockedKickReturnYards { get; init; }

    /// <summary>
    /// Total field goal return yards by the team in the game. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnYards")]
    public double? FieldGoalReturnYards { get; init; }

    /// <summary>
    /// Total quarterback hits by the team in the game. Note: This is a defensive stat that includes sacks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackHits")]
    public double? QuarterbackHits { get; init; }

    /// <summary>
    /// Total tackles for loss by the team in the game. Note: These are tackles behind the line of scrimmage for loss of yards (including sacks)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLoss")]
    public double? TacklesForLoss { get; init; }

    /// <summary>
    /// Total touchdowns scored by the defense
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveTouchdowns")]
    public double? DefensiveTouchdowns { get; init; }

    /// <summary>
    /// Total special teams touchdowns scored by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsTouchdowns")]
    public double? SpecialTeamsTouchdowns { get; init; }

    /// <summary>
    /// Whether the game is over (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsGameOver")]
    public bool? IsGameOver { get; init; }

    /// <summary>
    /// Fantasy points scored based on basic fantasy scoring system by the team's D/ST in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPoints")]
    public double? FantasyPoints { get; init; }

    /// <summary>
    /// Stadium of the event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stadium")]
    public string? Stadium { get; init; }

    /// <summary>
    /// Temperature at game start (Fahrenheit)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Temperature")]
    public int? Temperature { get; init; }

    /// <summary>
    /// The humidity percentage at the start of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Humidity")]
    public int? Humidity { get; init; }

    /// <summary>
    /// The wind speed at the start of the game (in MPH)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WindSpeed")]
    public int? WindSpeed { get; init; }

    /// <summary>
    /// Total third down attempts against the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownAttempts")]
    public double? ThirdDownAttempts { get; init; }

    /// <summary>
    /// Total third down conversions against the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThirdDownConversions")]
    public double? ThirdDownConversions { get; init; }

    /// <summary>
    /// Opponent's fourth down attempts against the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownAttempts")]
    public double? FourthDownAttempts { get; init; }

    /// <summary>
    /// Opponent's fourth down conversions against the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FourthDownConversions")]
    public double? FourthDownConversions { get; init; }

    /// <summary>
    /// Total number of points allowed by the team in the game to the opposing offense and special teams. Note: This field excludes points scored by the opponent's defense
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PointsAllowedByDefenseSpecialTeams")]
    public double? PointsAllowedByDefenseSpecialTeams { get; init; }

    /// <summary>
    /// The team's D/ST salary for FanDuel daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelSalary")]
    public int? FanDuelSalary { get; init; }

    /// <summary>
    /// The team's D/ST salary for DraftKings daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsSalary")]
    public int? DraftKingsSalary { get; init; }

    /// <summary>
    /// The team's D/ST salary as calculated by SportsDataIO (formerly known as FantasyData). Based on the same salary cap as DraftKings contests ($50,000)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDataSalary")]
    public int? FantasyDataSalary { get; init; }

    /// <summary>
    /// The player's salary for Victiv daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VictivSalary")]
    public int? VictivSalary { get; init; }

    /// <summary>
    /// Total successful two point conversion returns by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReturns")]
    public double? TwoPointConversionReturns { get; init; }

    /// <summary>
    /// Fantasy points based on FanDuel's scoring system by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFanDuel")]
    public double? FantasyPointsFanDuel { get; init; }

    /// <summary>
    /// Fantasy points based on DraftKings' scoring system by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// Offensive yards allowed by the team's defense in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveYardsAllowed")]
    public double? OffensiveYardsAllowed { get; init; }

    /// <summary>
    /// The player's salary for Yahoo daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooSalary")]
    public int? YahooSalary { get; init; }

    /// <summary>
    /// The unique PlayerID of the player as assigned by SportsDataIO for use when combining with player feeds. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// Fantasy points based on Yahoo's daily fantasy scoring system by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsYahoo")]
    public double? FantasyPointsYahoo { get; init; }

    /// <summary>
    /// Whether the team is home or away
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeOrAway")]
    public string? HomeOrAway { get; init; }

    /// <summary>
    /// The ranking of the opposing team's offense with regards to fantasy points allowed to fantasy DST
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRank")]
    public int? OpponentRank { get; init; }

    /// <summary>
    /// The ranking of the opposing team's offense with regards to fantasy points allowed to fantasy DST
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPositionRank")]
    public int? OpponentPositionRank { get; init; }

    /// <summary>
    /// The team's D/ST salary for FantasyDraft daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftSalary")]
    public int? FantasyDraftSalary { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The unique ID of this opponent team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentID")]
    public int? OpponentId { get; init; }

    /// <summary>
    /// The date of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The date and time of the game (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameID")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for this team's opponent. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalOpponentID")]
    public int? GlobalOpponentId { get; init; }

    /// <summary>
    /// The position of this team's D/ST; as listed by DraftKings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsPosition")]
    public string? DraftKingsPosition { get; init; }

    /// <summary>
    /// The position of this team's D/ST; as listed by FanDuel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelPosition")]
    public string? FanDuelPosition { get; init; }

    /// <summary>
    /// The position of this team's D/ST; as listed by FantasyDraft
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftPosition")]
    public string? FantasyDraftPosition { get; init; }

    /// <summary>
    /// The position of the team's defense/special teams unit, as listed on Yahoo's daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooPosition")]
    public string? YahooPosition { get; init; }

    /// <summary>
    /// "Unique ID of FantasyDefense record (subject to change; although it very rarely does).  Note: For a guaranteed static ID; use a combination of GameKey and Team"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDefenseID")]
    public int? FantasyDefenseId { get; init; }

    /// <summary>
    /// Unique ID of the score/game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreID")]
    public int? ScoreId { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed to opposing offensive players in the game. Note: positions include: QB; RB; WR; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelFantasyPointsAllowed")]
    public double? FanDuelFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing quarterbacks in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelQuarterbackFantasyPointsAllowed")]
    public double? FanDuelQuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing running backs in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelRunningbackFantasyPointsAllowed")]
    public double? FanDuelRunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing wide receivers in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelWideReceiverFantasyPointsAllowed")]
    public double? FanDuelWideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing tight ends in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelTightEndFantasyPointsAllowed")]
    public double? FanDuelTightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FanDuel fantasy points allowed by the team to opposing kickers in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelKickerFantasyPointsAllowed")]
    public double? FanDuelKickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed to opposing offensive players in the game. Note: positions include: QB; RB; WR; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsFantasyPointsAllowed")]
    public double? DraftKingsFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent quarterbacks in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsQuarterbackFantasyPointsAllowed")]
    public double? DraftKingsQuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent running backs in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsRunningbackFantasyPointsAllowed")]
    public double? DraftKingsRunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent wide receivers in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsWideReceiverFantasyPointsAllowed")]
    public double? DraftKingsWideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed by the team to opponent tight ends in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsTightEndFantasyPointsAllowed")]
    public double? DraftKingsTightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// DraftKings fantasy points allowed to opposing kickers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsKickerFantasyPointsAllowed")]
    public double? DraftKingsKickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing offensive players by the team in the game. Note: Offensive players include: QB, RB, WR, &amp; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooFantasyPointsAllowed")]
    public double? YahooFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing quarterbacks by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooQuarterbackFantasyPointsAllowed")]
    public double? YahooQuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing running backs by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooRunningbackFantasyPointsAllowed")]
    public double? YahooRunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing wide receivers by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooWideReceiverFantasyPointsAllowed")]
    public double? YahooWideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing tight ends by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooTightEndFantasyPointsAllowed")]
    public double? YahooTightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Total Yahoo fantasy points allowed to opposing kickers by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooKickerFantasyPointsAllowed")]
    public double? YahooKickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// Fantasy points based on FantasyDraft's scoring system by the team in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFantasyDraft")]
    public double? FantasyPointsFantasyDraft { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed to opposing offensive players in the game. Note: positions include: QB; RB; WR; TE
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftFantasyPointsAllowed")]
    public double? FantasyDraftFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing quarterbacks in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftQuarterbackFantasyPointsAllowed")]
    public double? FantasyDraftQuarterbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing running backs in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftRunningbackFantasyPointsAllowed")]
    public double? FantasyDraftRunningbackFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing wide receivers in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftWideReceiverFantasyPointsAllowed")]
    public double? FantasyDraftWideReceiverFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing tight ends in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftTightEndFantasyPointsAllowed")]
    public double? FantasyDraftTightEndFantasyPointsAllowed { get; init; }

    /// <summary>
    /// FantasyDraft fantasy points allowed by the team to opposing kickers in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftKickerFantasyPointsAllowed")]
    public double? FantasyDraftKickerFantasyPointsAllowed { get; init; }

    /// <summary>
    /// The details of the scoring plays this team DST recorded in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringDetails")]
    public IReadOnlyList<ScoringDetail>? ScoringDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
