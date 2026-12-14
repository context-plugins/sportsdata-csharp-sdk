using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// This field is expected to be NULL
/// </summary>
public record PlayerSeasonPlayerDetail
{
    /// <summary>
    /// The unique PlayerID of the player as assigned by SportsDataIO. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The type of season that this player corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=All-Star)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The NFL season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team that the player is on. Note: If this player is a free agent; this field is NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// Player's jersey number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Number")]
    public int? Number { get; init; }

    /// <summary>
    /// Player's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The primary position of the player. Possible Values: C; CB; DB; DE; DL; DT; FB; FS; G; ILB; K; KR; LB; LS; NT; OL; OLB; OT; P; QB; RB; S; SS; T; TE; WR
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

    /// <summary>
    /// The category of the player's position (OFF; DEF; ST)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PositionCategory")]
    public string? PositionCategory { get; init; }

    /// <summary>
    /// The total number of games that the player was active for in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Activated")]
    public int? Activated { get; init; }

    /// <summary>
    /// The total number of games played by the the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Played")]
    public int? Played { get; init; }

    /// <summary>
    /// Total games started (on offense or defense) by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Started")]
    public int? Started { get; init; }

    /// <summary>
    /// Total passes thrown by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingAttempts")]
    public double? PassingAttempts { get; init; }

    /// <summary>
    /// Total passes completed by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingCompletions")]
    public double? PassingCompletions { get; init; }

    /// <summary>
    /// Total passing yards by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYards")]
    public double? PassingYards { get; init; }

    /// <summary>
    /// The percentage of passes completed by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingCompletionPercentage")]
    public double? PassingCompletionPercentage { get; init; }

    /// <summary>
    /// Total average passing yards per attempt by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYardsPerAttempt")]
    public double? PassingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total average passing yards per completion by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYardsPerCompletion")]
    public double? PassingYardsPerCompletion { get; init; }

    /// <summary>
    /// Total passing touchdowns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingTouchdowns")]
    public double? PassingTouchdowns { get; init; }

    /// <summary>
    /// Total interceptions thrown by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingInterceptions")]
    public double? PassingInterceptions { get; init; }

    /// <summary>
    /// The passer rating of the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingRating")]
    public double? PassingRating { get; init; }

    /// <summary>
    /// Total yards of longest completion by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingLong")]
    public double? PassingLong { get; init; }

    /// <summary>
    /// The total number of times the player was sacked in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingSacks")]
    public double? PassingSacks { get; init; }

    /// <summary>
    /// Total yards lost by the player in the season as a result of being sacked
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingSackYards")]
    public double? PassingSackYards { get; init; }

    /// <summary>
    /// Total rushing attempts by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingAttempts")]
    public double? RushingAttempts { get; init; }

    /// <summary>
    /// Total rushing yards by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYards")]
    public double? RushingYards { get; init; }

    /// <summary>
    /// Total rushing yards per attempt by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYardsPerAttempt")]
    public double? RushingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total rushing touchdowns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingTouchdowns")]
    public double? RushingTouchdowns { get; init; }

    /// <summary>
    /// The longest rush by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingLong")]
    public double? RushingLong { get; init; }

    /// <summary>
    /// Total receiving targets by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingTargets")]
    public double? ReceivingTargets { get; init; }

    /// <summary>
    /// Total receptions by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Receptions")]
    public double? Receptions { get; init; }

    /// <summary>
    /// Total receiving yards by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYards")]
    public double? ReceivingYards { get; init; }

    /// <summary>
    /// Average receiving yards per reception by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYardsPerReception")]
    public double? ReceivingYardsPerReception { get; init; }

    /// <summary>
    /// Total receiving touchdowns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingTouchdowns")]
    public double? ReceivingTouchdowns { get; init; }

    /// <summary>
    /// The longest reception by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingLong")]
    public double? ReceivingLong { get; init; }

    /// <summary>
    /// Total fumbles by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fumbles")]
    public double? Fumbles { get; init; }

    /// <summary>
    /// Total fumbles lost by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesLost")]
    public double? FumblesLost { get; init; }

    /// <summary>
    /// Total punt returns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturns")]
    public double? PuntReturns { get; init; }

    /// <summary>
    /// Total punt return yards by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYards")]
    public double? PuntReturnYards { get; init; }

    /// <summary>
    /// Total average yards gained per punt return by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYardsPerAttempt")]
    public double? PuntReturnYardsPerAttempt { get; init; }

    /// <summary>
    /// Total punt return touchdowns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnTouchdowns")]
    public double? PuntReturnTouchdowns { get; init; }

    /// <summary>
    /// The longest punt return by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnLong")]
    public double? PuntReturnLong { get; init; }

    /// <summary>
    /// Total kickoff returns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturns")]
    public double? KickReturns { get; init; }

    /// <summary>
    /// Total kickoff return yards by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYards")]
    public double? KickReturnYards { get; init; }

    /// <summary>
    /// Average yards gained per kick return by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYardsPerAttempt")]
    public double? KickReturnYardsPerAttempt { get; init; }

    /// <summary>
    /// Total kickoff return touchdowns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnTouchdowns")]
    public double? KickReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest kick return by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnLong")]
    public double? KickReturnLong { get; init; }

    /// <summary>
    /// Total defensive solo (unassisted) tackles by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoloTackles")]
    public double? SoloTackles { get; init; }

    /// <summary>
    /// Total defensive assisted tackles by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistedTackles")]
    public double? AssistedTackles { get; init; }

    /// <summary>
    /// Total tackles for loss by the player in the season. Note: these are tackles behind the line of scrimmage for loss of yards (including sacks)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLoss")]
    public double? TacklesForLoss { get; init; }

    /// <summary>
    /// Total defensive sacks by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacks")]
    public double? Sacks { get; init; }

    /// <summary>
    /// Total defensive safeties scored by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SackYards")]
    public double? SackYards { get; init; }

    /// <summary>
    /// Total quarterback hits by the player in the season. Note: This is a defensive stat that includes sacks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackHits")]
    public double? QuarterbackHits { get; init; }

    /// <summary>
    /// Total passes defended by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassesDefended")]
    public double? PassesDefended { get; init; }

    /// <summary>
    /// Total fumbles forced on defense by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesForced")]
    public double? FumblesForced { get; init; }

    /// <summary>
    /// Total defensive fumble recoveries by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesRecovered")]
    public double? FumblesRecovered { get; init; }

    /// <summary>
    /// Total fumble return yards by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnYards")]
    public double? FumbleReturnYards { get; init; }

    /// <summary>
    /// Total fumble return touchdowns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnTouchdowns")]
    public double? FumbleReturnTouchdowns { get; init; }

    /// <summary>
    /// Total defensive interceptions by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interceptions")]
    public double? Interceptions { get; init; }

    /// <summary>
    /// Total defensive interception return yards by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnYards")]
    public double? InterceptionReturnYards { get; init; }

    /// <summary>
    /// Total defensive interception return touchdowns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnTouchdowns")]
    public double? InterceptionReturnTouchdowns { get; init; }

    /// <summary>
    /// Total blocked kicks by the player in the season. Note: BlockedKicks include Field Goals and Punts but NOT Extra Points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKicks")]
    public double? BlockedKicks { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsSoloTackles")]
    public double? SpecialTeamsSoloTackles { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsAssistedTackles")]
    public double? SpecialTeamsAssistedTackles { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiscSoloTackles")]
    public double? MiscSoloTackles { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiscAssistedTackles")]
    public double? MiscAssistedTackles { get; init; }

    /// <summary>
    /// Total number of punts by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Punts")]
    public double? Punts { get; init; }

    /// <summary>
    /// Total punt yards by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntYards")]
    public double? PuntYards { get; init; }

    /// <summary>
    /// The average number of yards per punt by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntAverage")]
    public double? PuntAverage { get; init; }

    /// <summary>
    /// Total field goals attempted by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsAttempted")]
    public double? FieldGoalsAttempted { get; init; }

    /// <summary>
    /// Total field goals made by the player in season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade")]
    public double? FieldGoalsMade { get; init; }

    /// <summary>
    /// Longest field goal made by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsLongestMade")]
    public double? FieldGoalsLongestMade { get; init; }

    /// <summary>
    /// Total extra points made by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsMade")]
    public double? ExtraPointsMade { get; init; }

    /// <summary>
    /// Total successful two point conversion passes by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionPasses")]
    public double? TwoPointConversionPasses { get; init; }

    /// <summary>
    /// Total successful two point conversion rushes by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionRuns")]
    public double? TwoPointConversionRuns { get; init; }

    /// <summary>
    /// Total successful two point conversion receptions by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReceptions")]
    public double? TwoPointConversionReceptions { get; init; }

    /// <summary>
    /// Fantasy points scored based on basic fantasy scoring system by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPoints")]
    public double? FantasyPoints { get; init; }

    /// <summary>
    /// Fantasy points scored based on basic PPR fantasy scoring system by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsPPR")]
    public double? FantasyPointsPpr { get; init; }

    /// <summary>
    /// Total percentage of receiving targets that were receptions by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceptionPercentage")]
    public double? ReceptionPercentage { get; init; }

    /// <summary>
    /// Average receiving yards per target by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYardsPerTarget")]
    public double? ReceivingYardsPerTarget { get; init; }

    /// <summary>
    /// Total tackles (solo &amp; assisted) by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tackles")]
    public double? Tackles { get; init; }

    /// <summary>
    /// Total offensive touchdowns scored by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveTouchdowns")]
    public double? OffensiveTouchdowns { get; init; }

    /// <summary>
    /// Total defensive touchdowns scored by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveTouchdowns")]
    public double? DefensiveTouchdowns { get; init; }

    /// <summary>
    /// Total special teams touchdowns scored by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsTouchdowns")]
    public double? SpecialTeamsTouchdowns { get; init; }

    /// <summary>
    /// Total touchdowns scored by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Touchdowns")]
    public double? Touchdowns { get; init; }

    /// <summary>
    /// The player's fantasy football position. Possible values: QB, RB, WR, TE, DL, LB, DB, K, P, OL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPosition")]
    public string? FantasyPosition { get; init; }

    /// <summary>
    /// Total field goal attempts made by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalPercentage")]
    public double? FieldGoalPercentage { get; init; }

    /// <summary>
    /// Unique ID of PlayerSeason record (subject to change, although it very rarely does).  For a static ID, use a combination of SeasonType, Season and PlayerID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerSeasonID")]
    public int? PlayerSeasonId { get; init; }

    /// <summary>
    /// Total own fumble recoveries by the player in the season. Note: this fumble doesn't result in a turnover - the fumbling team recovers the fumble
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesOwnRecoveries")]
    public double? FumblesOwnRecoveries { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesOutOfBounds")]
    public double? FumblesOutOfBounds { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnFairCatches")]
    public double? KickReturnFairCatches { get; init; }

    /// <summary>
    /// This field is deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnFairCatches")]
    public double? PuntReturnFairCatches { get; init; }

    /// <summary>
    /// Total punts that resulted in touchbacks by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntTouchbacks")]
    public double? PuntTouchbacks { get; init; }

    /// <summary>
    /// Total punts downed inside the 20 yard line by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntInside20")]
    public double? PuntInside20 { get; init; }

    /// <summary>
    /// The average net yards per punt by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntNetAverage")]
    public double? PuntNetAverage { get; init; }

    /// <summary>
    /// Total extra point kicks attempted by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsAttempted")]
    public double? ExtraPointsAttempted { get; init; }

    /// <summary>
    /// Total blocked kick recovery return touchdowns for the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnTouchdowns")]
    public double? BlockedKickReturnTouchdowns { get; init; }

    /// <summary>
    /// Total field goal return touchdowns by the player in the season. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnTouchdowns")]
    public double? FieldGoalReturnTouchdowns { get; init; }

    /// <summary>
    /// Defensive safeties (sacks in end zone, solo tackles in end zone, blocked kicks that went out of bounds in the end zone)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Safeties")]
    public double? Safeties { get; init; }

    /// <summary>
    /// Total field goals by the player that were blocked in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsHadBlocked")]
    public double? FieldGoalsHadBlocked { get; init; }

    /// <summary>
    /// Total punts by the player that were blocked in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntsHadBlocked")]
    public double? PuntsHadBlocked { get; init; }

    /// <summary>
    /// Total extra point kick attempts by the player that were blocked in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsHadBlocked")]
    public double? ExtraPointsHadBlocked { get; init; }

    /// <summary>
    /// The longest punt by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntLong")]
    public double? PuntLong { get; init; }

    /// <summary>
    /// Total blocked kick recovery return yards for the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnYards")]
    public double? BlockedKickReturnYards { get; init; }

    /// <summary>
    /// Total field goal return yards by the player in the season. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnYards")]
    public double? FieldGoalReturnYards { get; init; }

    /// <summary>
    /// The net yards of the punts by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntNetYards")]
    public double? PuntNetYards { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsFumblesForced")]
    public double? SpecialTeamsFumblesForced { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsFumblesRecovered")]
    public double? SpecialTeamsFumblesRecovered { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiscFumblesForced")]
    public double? MiscFumblesForced { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MiscFumblesRecovered")]
    public double? MiscFumblesRecovered { get; init; }

    /// <summary>
    /// The first initial and last name of the player (J. Doe)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortName")]
    public string? ShortName { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SafetiesAllowed")]
    public double? SafetiesAllowed { get; init; }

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
    /// Total snaps this player played on offensive in the season. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveSnapsPlayed")]
    public int? OffensiveSnapsPlayed { get; init; }

    /// <summary>
    /// Total snaps this player played on defense in the season. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveSnapsPlayed")]
    public int? DefensiveSnapsPlayed { get; init; }

    /// <summary>
    /// Total snaps this player played on special teams in the season. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsSnapsPlayed")]
    public int? SpecialTeamsSnapsPlayed { get; init; }

    /// <summary>
    /// Total offensive snaps this player's team played in the season. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveTeamSnaps")]
    public int? OffensiveTeamSnaps { get; init; }

    /// <summary>
    /// Total defensive snaps this player's team played in the season. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveTeamSnaps")]
    public int? DefensiveTeamSnaps { get; init; }

    /// <summary>
    /// Total special teams snaps this player's team played in the season. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsTeamSnaps")]
    public int? SpecialTeamsTeamSnaps { get; init; }

    /// <summary>
    /// Player's dollar value in a $200 salary cap auction draft.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuctionValue")]
    public double? AuctionValue { get; init; }

    /// <summary>
    /// Player's dollar value in a $200 salary cap PPR auction draft.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuctionValuePPR")]
    public double? AuctionValuePpr { get; init; }

    /// <summary>
    /// Total successful two point conversion returns by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReturns")]
    public double? TwoPointConversionReturns { get; init; }

    /// <summary>
    /// Fantasy points based on FanDuel's scoring system by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFanDuel")]
    public double? FantasyPointsFanDuel { get; init; }

    /// <summary>
    /// Total field goals of 0 to 19 yards made by the player in season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade0to19")]
    public double? FieldGoalsMade0To19 { get; init; }

    /// <summary>
    /// Total field goals of 20 to 29 yards made by the player in season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade20to29")]
    public double? FieldGoalsMade20To29 { get; init; }

    /// <summary>
    /// Total field goals of 30 to 39 yards made by the player in season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade30to39")]
    public double? FieldGoalsMade30To39 { get; init; }

    /// <summary>
    /// Total field goals of 40 to 49 yards made by the player in season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade40to49")]
    public double? FieldGoalsMade40To49 { get; init; }

    /// <summary>
    /// Total field goals of 50+ yards made by the player in season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade50Plus")]
    public double? FieldGoalsMade50Plus { get; init; }

    /// <summary>
    /// Fantasy points based on DraftKings' scoring system by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// Fantasy points based on Yahoo's daily fantasy scoring system by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsYahoo")]
    public double? FantasyPointsYahoo { get; init; }

    /// <summary>
    /// The average draft position of the player in re-draft leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPosition")]
    public double? AverageDraftPosition { get; init; }

    /// <summary>
    /// The average draft position of this player in Points Per Reception (PPR) leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPositionPPR")]
    public double? AverageDraftPositionPpr { get; init; }

    /// <summary>
    /// The unique ID of the team that the player is on. Note: If the player is a free agent; this field is NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// Fantasy points based on FantasyDraft's scoring system by the player in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFantasyDraft")]
    public double? FantasyPointsFantasyDraft { get; init; }

    /// <summary>
    /// The details of the scoring plays this player recorded in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringDetails")]
    public IReadOnlyList<ScoringDetail>? ScoringDetails { get; init; }

    /// <summary>
    /// The average draft position of this rookie in Points Per Reception (PPR) leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPositionRookie")]
    public double? AverageDraftPositionRookie { get; init; }

    /// <summary>
    /// The average draft position of this player in dynasty drafts leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPositionDynasty")]
    public double? AverageDraftPositionDynasty { get; init; }

    /// <summary>
    /// The average draft position of this player in 2 Quarterback leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageDraftPosition2QB")]
    public double? AverageDraftPosition2Qb { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveFumbleRecoveryTouchdowns")]
    public int? OffensiveFumbleRecoveryTouchdowns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlayerSeasonPlayerDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlayerId.ValueEquals(other.PlayerId)
            && SeasonType.ValueEquals(other.SeasonType)
            && Season.ValueEquals(other.Season)
            && Team.ValueEquals(other.Team)
            && Number.ValueEquals(other.Number)
            && Name.ValueEquals(other.Name)
            && Position.ValueEquals(other.Position)
            && PositionCategory.ValueEquals(other.PositionCategory)
            && Activated.ValueEquals(other.Activated)
            && Played.ValueEquals(other.Played)
            && Started.ValueEquals(other.Started)
            && PassingAttempts.ValueEquals(other.PassingAttempts)
            && PassingCompletions.ValueEquals(other.PassingCompletions)
            && PassingYards.ValueEquals(other.PassingYards)
            && PassingCompletionPercentage.ValueEquals(other.PassingCompletionPercentage)
            && PassingYardsPerAttempt.ValueEquals(other.PassingYardsPerAttempt)
            && PassingYardsPerCompletion.ValueEquals(other.PassingYardsPerCompletion)
            && PassingTouchdowns.ValueEquals(other.PassingTouchdowns)
            && PassingInterceptions.ValueEquals(other.PassingInterceptions)
            && PassingRating.ValueEquals(other.PassingRating)
            && PassingLong.ValueEquals(other.PassingLong)
            && PassingSacks.ValueEquals(other.PassingSacks)
            && PassingSackYards.ValueEquals(other.PassingSackYards)
            && RushingAttempts.ValueEquals(other.RushingAttempts)
            && RushingYards.ValueEquals(other.RushingYards)
            && RushingYardsPerAttempt.ValueEquals(other.RushingYardsPerAttempt)
            && RushingTouchdowns.ValueEquals(other.RushingTouchdowns)
            && RushingLong.ValueEquals(other.RushingLong)
            && ReceivingTargets.ValueEquals(other.ReceivingTargets)
            && Receptions.ValueEquals(other.Receptions)
            && ReceivingYards.ValueEquals(other.ReceivingYards)
            && ReceivingYardsPerReception.ValueEquals(other.ReceivingYardsPerReception)
            && ReceivingTouchdowns.ValueEquals(other.ReceivingTouchdowns)
            && ReceivingLong.ValueEquals(other.ReceivingLong)
            && Fumbles.ValueEquals(other.Fumbles)
            && FumblesLost.ValueEquals(other.FumblesLost)
            && PuntReturns.ValueEquals(other.PuntReturns)
            && PuntReturnYards.ValueEquals(other.PuntReturnYards)
            && PuntReturnYardsPerAttempt.ValueEquals(other.PuntReturnYardsPerAttempt)
            && PuntReturnTouchdowns.ValueEquals(other.PuntReturnTouchdowns)
            && PuntReturnLong.ValueEquals(other.PuntReturnLong)
            && KickReturns.ValueEquals(other.KickReturns)
            && KickReturnYards.ValueEquals(other.KickReturnYards)
            && KickReturnYardsPerAttempt.ValueEquals(other.KickReturnYardsPerAttempt)
            && KickReturnTouchdowns.ValueEquals(other.KickReturnTouchdowns)
            && KickReturnLong.ValueEquals(other.KickReturnLong)
            && SoloTackles.ValueEquals(other.SoloTackles)
            && AssistedTackles.ValueEquals(other.AssistedTackles)
            && TacklesForLoss.ValueEquals(other.TacklesForLoss)
            && Sacks.ValueEquals(other.Sacks)
            && SackYards.ValueEquals(other.SackYards)
            && QuarterbackHits.ValueEquals(other.QuarterbackHits)
            && PassesDefended.ValueEquals(other.PassesDefended)
            && FumblesForced.ValueEquals(other.FumblesForced)
            && FumblesRecovered.ValueEquals(other.FumblesRecovered)
            && FumbleReturnYards.ValueEquals(other.FumbleReturnYards)
            && FumbleReturnTouchdowns.ValueEquals(other.FumbleReturnTouchdowns)
            && Interceptions.ValueEquals(other.Interceptions)
            && InterceptionReturnYards.ValueEquals(other.InterceptionReturnYards)
            && InterceptionReturnTouchdowns.ValueEquals(other.InterceptionReturnTouchdowns)
            && BlockedKicks.ValueEquals(other.BlockedKicks)
            && SpecialTeamsSoloTackles.ValueEquals(other.SpecialTeamsSoloTackles)
            && SpecialTeamsAssistedTackles.ValueEquals(other.SpecialTeamsAssistedTackles)
            && MiscSoloTackles.ValueEquals(other.MiscSoloTackles)
            && MiscAssistedTackles.ValueEquals(other.MiscAssistedTackles)
            && Punts.ValueEquals(other.Punts)
            && PuntYards.ValueEquals(other.PuntYards)
            && PuntAverage.ValueEquals(other.PuntAverage)
            && FieldGoalsAttempted.ValueEquals(other.FieldGoalsAttempted)
            && FieldGoalsMade.ValueEquals(other.FieldGoalsMade)
            && FieldGoalsLongestMade.ValueEquals(other.FieldGoalsLongestMade)
            && ExtraPointsMade.ValueEquals(other.ExtraPointsMade)
            && TwoPointConversionPasses.ValueEquals(other.TwoPointConversionPasses)
            && TwoPointConversionRuns.ValueEquals(other.TwoPointConversionRuns)
            && TwoPointConversionReceptions.ValueEquals(other.TwoPointConversionReceptions)
            && FantasyPoints.ValueEquals(other.FantasyPoints)
            && FantasyPointsPpr.ValueEquals(other.FantasyPointsPpr)
            && ReceptionPercentage.ValueEquals(other.ReceptionPercentage)
            && ReceivingYardsPerTarget.ValueEquals(other.ReceivingYardsPerTarget)
            && Tackles.ValueEquals(other.Tackles)
            && OffensiveTouchdowns.ValueEquals(other.OffensiveTouchdowns)
            && DefensiveTouchdowns.ValueEquals(other.DefensiveTouchdowns)
            && SpecialTeamsTouchdowns.ValueEquals(other.SpecialTeamsTouchdowns)
            && Touchdowns.ValueEquals(other.Touchdowns)
            && FantasyPosition.ValueEquals(other.FantasyPosition)
            && FieldGoalPercentage.ValueEquals(other.FieldGoalPercentage)
            && PlayerSeasonId.ValueEquals(other.PlayerSeasonId)
            && FumblesOwnRecoveries.ValueEquals(other.FumblesOwnRecoveries)
            && FumblesOutOfBounds.ValueEquals(other.FumblesOutOfBounds)
            && KickReturnFairCatches.ValueEquals(other.KickReturnFairCatches)
            && PuntReturnFairCatches.ValueEquals(other.PuntReturnFairCatches)
            && PuntTouchbacks.ValueEquals(other.PuntTouchbacks)
            && PuntInside20.ValueEquals(other.PuntInside20)
            && PuntNetAverage.ValueEquals(other.PuntNetAverage)
            && ExtraPointsAttempted.ValueEquals(other.ExtraPointsAttempted)
            && BlockedKickReturnTouchdowns.ValueEquals(other.BlockedKickReturnTouchdowns)
            && FieldGoalReturnTouchdowns.ValueEquals(other.FieldGoalReturnTouchdowns)
            && Safeties.ValueEquals(other.Safeties)
            && FieldGoalsHadBlocked.ValueEquals(other.FieldGoalsHadBlocked)
            && PuntsHadBlocked.ValueEquals(other.PuntsHadBlocked)
            && ExtraPointsHadBlocked.ValueEquals(other.ExtraPointsHadBlocked)
            && PuntLong.ValueEquals(other.PuntLong)
            && BlockedKickReturnYards.ValueEquals(other.BlockedKickReturnYards)
            && FieldGoalReturnYards.ValueEquals(other.FieldGoalReturnYards)
            && PuntNetYards.ValueEquals(other.PuntNetYards)
            && SpecialTeamsFumblesForced.ValueEquals(other.SpecialTeamsFumblesForced)
            && SpecialTeamsFumblesRecovered.ValueEquals(other.SpecialTeamsFumblesRecovered)
            && MiscFumblesForced.ValueEquals(other.MiscFumblesForced)
            && MiscFumblesRecovered.ValueEquals(other.MiscFumblesRecovered)
            && ShortName.ValueEquals(other.ShortName)
            && SafetiesAllowed.ValueEquals(other.SafetiesAllowed)
            && Temperature.ValueEquals(other.Temperature)
            && Humidity.ValueEquals(other.Humidity)
            && WindSpeed.ValueEquals(other.WindSpeed)
            && OffensiveSnapsPlayed.ValueEquals(other.OffensiveSnapsPlayed)
            && DefensiveSnapsPlayed.ValueEquals(other.DefensiveSnapsPlayed)
            && SpecialTeamsSnapsPlayed.ValueEquals(other.SpecialTeamsSnapsPlayed)
            && OffensiveTeamSnaps.ValueEquals(other.OffensiveTeamSnaps)
            && DefensiveTeamSnaps.ValueEquals(other.DefensiveTeamSnaps)
            && SpecialTeamsTeamSnaps.ValueEquals(other.SpecialTeamsTeamSnaps)
            && AuctionValue.ValueEquals(other.AuctionValue)
            && AuctionValuePpr.ValueEquals(other.AuctionValuePpr)
            && TwoPointConversionReturns.ValueEquals(other.TwoPointConversionReturns)
            && FantasyPointsFanDuel.ValueEquals(other.FantasyPointsFanDuel)
            && FieldGoalsMade0To19.ValueEquals(other.FieldGoalsMade0To19)
            && FieldGoalsMade20To29.ValueEquals(other.FieldGoalsMade20To29)
            && FieldGoalsMade30To39.ValueEquals(other.FieldGoalsMade30To39)
            && FieldGoalsMade40To49.ValueEquals(other.FieldGoalsMade40To49)
            && FieldGoalsMade50Plus.ValueEquals(other.FieldGoalsMade50Plus)
            && FantasyPointsDraftKings.ValueEquals(other.FantasyPointsDraftKings)
            && FantasyPointsYahoo.ValueEquals(other.FantasyPointsYahoo)
            && AverageDraftPosition.ValueEquals(other.AverageDraftPosition)
            && AverageDraftPositionPpr.ValueEquals(other.AverageDraftPositionPpr)
            && TeamId.ValueEquals(other.TeamId)
            && GlobalTeamId.ValueEquals(other.GlobalTeamId)
            && FantasyPointsFantasyDraft.ValueEquals(other.FantasyPointsFantasyDraft)
            && ScoringDetails.ValueEquals(other.ScoringDetails)
            && AverageDraftPositionRookie.ValueEquals(other.AverageDraftPositionRookie)
            && AverageDraftPositionDynasty.ValueEquals(other.AverageDraftPositionDynasty)
            && AverageDraftPosition2Qb.ValueEquals(other.AverageDraftPosition2Qb)
            && OffensiveFumbleRecoveryTouchdowns.ValueEquals(other.OffensiveFumbleRecoveryTouchdowns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlayerId);
        hash.AddValue(SeasonType);
        hash.AddValue(Season);
        hash.AddValue(Team);
        hash.AddValue(Number);
        hash.AddValue(Name);
        hash.AddValue(Position);
        hash.AddValue(PositionCategory);
        hash.AddValue(Activated);
        hash.AddValue(Played);
        hash.AddValue(Started);
        hash.AddValue(PassingAttempts);
        hash.AddValue(PassingCompletions);
        hash.AddValue(PassingYards);
        hash.AddValue(PassingCompletionPercentage);
        hash.AddValue(PassingYardsPerAttempt);
        hash.AddValue(PassingYardsPerCompletion);
        hash.AddValue(PassingTouchdowns);
        hash.AddValue(PassingInterceptions);
        hash.AddValue(PassingRating);
        hash.AddValue(PassingLong);
        hash.AddValue(PassingSacks);
        hash.AddValue(PassingSackYards);
        hash.AddValue(RushingAttempts);
        hash.AddValue(RushingYards);
        hash.AddValue(RushingYardsPerAttempt);
        hash.AddValue(RushingTouchdowns);
        hash.AddValue(RushingLong);
        hash.AddValue(ReceivingTargets);
        hash.AddValue(Receptions);
        hash.AddValue(ReceivingYards);
        hash.AddValue(ReceivingYardsPerReception);
        hash.AddValue(ReceivingTouchdowns);
        hash.AddValue(ReceivingLong);
        hash.AddValue(Fumbles);
        hash.AddValue(FumblesLost);
        hash.AddValue(PuntReturns);
        hash.AddValue(PuntReturnYards);
        hash.AddValue(PuntReturnYardsPerAttempt);
        hash.AddValue(PuntReturnTouchdowns);
        hash.AddValue(PuntReturnLong);
        hash.AddValue(KickReturns);
        hash.AddValue(KickReturnYards);
        hash.AddValue(KickReturnYardsPerAttempt);
        hash.AddValue(KickReturnTouchdowns);
        hash.AddValue(KickReturnLong);
        hash.AddValue(SoloTackles);
        hash.AddValue(AssistedTackles);
        hash.AddValue(TacklesForLoss);
        hash.AddValue(Sacks);
        hash.AddValue(SackYards);
        hash.AddValue(QuarterbackHits);
        hash.AddValue(PassesDefended);
        hash.AddValue(FumblesForced);
        hash.AddValue(FumblesRecovered);
        hash.AddValue(FumbleReturnYards);
        hash.AddValue(FumbleReturnTouchdowns);
        hash.AddValue(Interceptions);
        hash.AddValue(InterceptionReturnYards);
        hash.AddValue(InterceptionReturnTouchdowns);
        hash.AddValue(BlockedKicks);
        hash.AddValue(SpecialTeamsSoloTackles);
        hash.AddValue(SpecialTeamsAssistedTackles);
        hash.AddValue(MiscSoloTackles);
        hash.AddValue(MiscAssistedTackles);
        hash.AddValue(Punts);
        hash.AddValue(PuntYards);
        hash.AddValue(PuntAverage);
        hash.AddValue(FieldGoalsAttempted);
        hash.AddValue(FieldGoalsMade);
        hash.AddValue(FieldGoalsLongestMade);
        hash.AddValue(ExtraPointsMade);
        hash.AddValue(TwoPointConversionPasses);
        hash.AddValue(TwoPointConversionRuns);
        hash.AddValue(TwoPointConversionReceptions);
        hash.AddValue(FantasyPoints);
        hash.AddValue(FantasyPointsPpr);
        hash.AddValue(ReceptionPercentage);
        hash.AddValue(ReceivingYardsPerTarget);
        hash.AddValue(Tackles);
        hash.AddValue(OffensiveTouchdowns);
        hash.AddValue(DefensiveTouchdowns);
        hash.AddValue(SpecialTeamsTouchdowns);
        hash.AddValue(Touchdowns);
        hash.AddValue(FantasyPosition);
        hash.AddValue(FieldGoalPercentage);
        hash.AddValue(PlayerSeasonId);
        hash.AddValue(FumblesOwnRecoveries);
        hash.AddValue(FumblesOutOfBounds);
        hash.AddValue(KickReturnFairCatches);
        hash.AddValue(PuntReturnFairCatches);
        hash.AddValue(PuntTouchbacks);
        hash.AddValue(PuntInside20);
        hash.AddValue(PuntNetAverage);
        hash.AddValue(ExtraPointsAttempted);
        hash.AddValue(BlockedKickReturnTouchdowns);
        hash.AddValue(FieldGoalReturnTouchdowns);
        hash.AddValue(Safeties);
        hash.AddValue(FieldGoalsHadBlocked);
        hash.AddValue(PuntsHadBlocked);
        hash.AddValue(ExtraPointsHadBlocked);
        hash.AddValue(PuntLong);
        hash.AddValue(BlockedKickReturnYards);
        hash.AddValue(FieldGoalReturnYards);
        hash.AddValue(PuntNetYards);
        hash.AddValue(SpecialTeamsFumblesForced);
        hash.AddValue(SpecialTeamsFumblesRecovered);
        hash.AddValue(MiscFumblesForced);
        hash.AddValue(MiscFumblesRecovered);
        hash.AddValue(ShortName);
        hash.AddValue(SafetiesAllowed);
        hash.AddValue(Temperature);
        hash.AddValue(Humidity);
        hash.AddValue(WindSpeed);
        hash.AddValue(OffensiveSnapsPlayed);
        hash.AddValue(DefensiveSnapsPlayed);
        hash.AddValue(SpecialTeamsSnapsPlayed);
        hash.AddValue(OffensiveTeamSnaps);
        hash.AddValue(DefensiveTeamSnaps);
        hash.AddValue(SpecialTeamsTeamSnaps);
        hash.AddValue(AuctionValue);
        hash.AddValue(AuctionValuePpr);
        hash.AddValue(TwoPointConversionReturns);
        hash.AddValue(FantasyPointsFanDuel);
        hash.AddValue(FieldGoalsMade0To19);
        hash.AddValue(FieldGoalsMade20To29);
        hash.AddValue(FieldGoalsMade30To39);
        hash.AddValue(FieldGoalsMade40To49);
        hash.AddValue(FieldGoalsMade50Plus);
        hash.AddValue(FantasyPointsDraftKings);
        hash.AddValue(FantasyPointsYahoo);
        hash.AddValue(AverageDraftPosition);
        hash.AddValue(AverageDraftPositionPpr);
        hash.AddValue(TeamId);
        hash.AddValue(GlobalTeamId);
        hash.AddValue(FantasyPointsFantasyDraft);
        hash.AddValue(ScoringDetails);
        hash.AddValue(AverageDraftPositionRookie);
        hash.AddValue(AverageDraftPositionDynasty);
        hash.AddValue(AverageDraftPosition2Qb);
        hash.AddValue(OffensiveFumbleRecoveryTouchdowns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
