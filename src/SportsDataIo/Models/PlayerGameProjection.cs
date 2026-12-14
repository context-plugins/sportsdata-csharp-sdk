using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerGameProjection
{
    /// <summary>
    /// A 9 digit unique code identifying the game that this record corresponds to. The GameID is composed of Season; SeasonType; Week and HomeTeam.. Note: This value will be NULL for bye weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameKey")]
    public string? GameKey { get; init; }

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
    /// The NFL season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The date and time the game is scheduled to start
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameDate")]
    public string? GameDate { get; init; }

    /// <summary>
    /// The NFL week of the game (regular season: 1 to 18; preseason: 0 to 4; postseason: 1 to 4). Note: seasons after 2021 will have only 3 preseason weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team that the player is on. Note: if this player is a free agent; this field is NULL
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
    /// Whether the team is home or away
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeOrAway")]
    public string? HomeOrAway { get; init; }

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
    /// Whether or not the player was active for the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Activated")]
    public int? Activated { get; init; }

    /// <summary>
    /// Whether the player played at least one snap in the game Note: Will return "1" if player played at least one snap and "0" if they did not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Played")]
    public int? Played { get; init; }

    /// <summary>
    /// Whether the player started the game (on offensive or defense). Note: Started = 1 / Did Not Start = 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Started")]
    public int? Started { get; init; }

    /// <summary>
    /// Total passes thrown by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingAttempts")]
    public double? PassingAttempts { get; init; }

    /// <summary>
    /// Total passes completed by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingCompletions")]
    public double? PassingCompletions { get; init; }

    /// <summary>
    /// Total passing yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYards")]
    public double? PassingYards { get; init; }

    /// <summary>
    /// The percentage of passes completed by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingCompletionPercentage")]
    public double? PassingCompletionPercentage { get; init; }

    /// <summary>
    /// Total average passing yards per attempt by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYardsPerAttempt")]
    public double? PassingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total average passing yards per completion by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingYardsPerCompletion")]
    public double? PassingYardsPerCompletion { get; init; }

    /// <summary>
    /// Total passing touchdowns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingTouchdowns")]
    public double? PassingTouchdowns { get; init; }

    /// <summary>
    /// Total interceptions thrown by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingInterceptions")]
    public double? PassingInterceptions { get; init; }

    /// <summary>
    /// The passer rating of the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingRating")]
    public double? PassingRating { get; init; }

    /// <summary>
    /// Total yards of longest completion by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingLong")]
    public double? PassingLong { get; init; }

    /// <summary>
    /// The total number of times the player was sacked in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingSacks")]
    public double? PassingSacks { get; init; }

    /// <summary>
    /// Total yards lost by the player in the game as a result of being sacked
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassingSackYards")]
    public double? PassingSackYards { get; init; }

    /// <summary>
    /// Total rushing attempts by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingAttempts")]
    public double? RushingAttempts { get; init; }

    /// <summary>
    /// Total rushing yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYards")]
    public double? RushingYards { get; init; }

    /// <summary>
    /// Total rushing yards per attempt by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingYardsPerAttempt")]
    public double? RushingYardsPerAttempt { get; init; }

    /// <summary>
    /// Total rushing touchdowns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingTouchdowns")]
    public double? RushingTouchdowns { get; init; }

    /// <summary>
    /// The longest rush by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RushingLong")]
    public double? RushingLong { get; init; }

    /// <summary>
    /// Total receiving targets by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingTargets")]
    public double? ReceivingTargets { get; init; }

    /// <summary>
    /// Total receptions by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Receptions")]
    public double? Receptions { get; init; }

    /// <summary>
    /// Total receiving yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYards")]
    public double? ReceivingYards { get; init; }

    /// <summary>
    /// Average receiving yards per reception by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYardsPerReception")]
    public double? ReceivingYardsPerReception { get; init; }

    /// <summary>
    /// Total receiving touchdowns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingTouchdowns")]
    public double? ReceivingTouchdowns { get; init; }

    /// <summary>
    /// The longest reception by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingLong")]
    public double? ReceivingLong { get; init; }

    /// <summary>
    /// Total fumbles by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fumbles")]
    public double? Fumbles { get; init; }

    /// <summary>
    /// Total fumbles lost by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesLost")]
    public double? FumblesLost { get; init; }

    /// <summary>
    /// Total punt returns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturns")]
    public double? PuntReturns { get; init; }

    /// <summary>
    /// Total punt return yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYards")]
    public double? PuntReturnYards { get; init; }

    /// <summary>
    /// Total average yards gained per punt return by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnYardsPerAttempt")]
    public double? PuntReturnYardsPerAttempt { get; init; }

    /// <summary>
    /// Total punt return touchdowns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnTouchdowns")]
    public double? PuntReturnTouchdowns { get; init; }

    /// <summary>
    /// The longest punt return by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnLong")]
    public double? PuntReturnLong { get; init; }

    /// <summary>
    /// Total kickoff returns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturns")]
    public double? KickReturns { get; init; }

    /// <summary>
    /// Total kickoff return yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYards")]
    public double? KickReturnYards { get; init; }

    /// <summary>
    /// Average yards gained per kick return by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnYardsPerAttempt")]
    public double? KickReturnYardsPerAttempt { get; init; }

    /// <summary>
    /// Total kickoff return touchdowns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnTouchdowns")]
    public double? KickReturnTouchdowns { get; init; }

    /// <summary>
    /// Longest kick return by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KickReturnLong")]
    public double? KickReturnLong { get; init; }

    /// <summary>
    /// Total defensive solo (unassisted) tackles by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SoloTackles")]
    public double? SoloTackles { get; init; }

    /// <summary>
    /// Total defensive assisted tackles by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssistedTackles")]
    public double? AssistedTackles { get; init; }

    /// <summary>
    /// Total tackles for loss by the player in the game. Note: these are tackles behind the line of scrimmage for loss of yards (including sacks)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TacklesForLoss")]
    public double? TacklesForLoss { get; init; }

    /// <summary>
    /// Total defensive sacks by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacks")]
    public double? Sacks { get; init; }

    /// <summary>
    /// Total defensive sacks yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SackYards")]
    public double? SackYards { get; init; }

    /// <summary>
    /// Total quarterback hits by the player in the game. Note: This is a defensive stat that includes sacks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterbackHits")]
    public double? QuarterbackHits { get; init; }

    /// <summary>
    /// Total passes defended by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PassesDefended")]
    public double? PassesDefended { get; init; }

    /// <summary>
    /// Total fumbles forced on defense by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesForced")]
    public double? FumblesForced { get; init; }

    /// <summary>
    /// Total defensive fumble recoveries by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumblesRecovered")]
    public double? FumblesRecovered { get; init; }

    /// <summary>
    /// Total fumble return yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnYards")]
    public double? FumbleReturnYards { get; init; }

    /// <summary>
    /// Total fumble return touchdowns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FumbleReturnTouchdowns")]
    public double? FumbleReturnTouchdowns { get; init; }

    /// <summary>
    /// Total defensive interceptions by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Interceptions")]
    public double? Interceptions { get; init; }

    /// <summary>
    /// Total defensive interception return yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnYards")]
    public double? InterceptionReturnYards { get; init; }

    /// <summary>
    /// Total defensive interception return touchdowns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterceptionReturnTouchdowns")]
    public double? InterceptionReturnTouchdowns { get; init; }

    /// <summary>
    /// Total blocked kicks by the player in the game. Note: BlockedKicks include Field Goals and Punts but NOT Extra Points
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
    /// Total number of punts by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Punts")]
    public double? Punts { get; init; }

    /// <summary>
    /// Total punt yards by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntYards")]
    public double? PuntYards { get; init; }

    /// <summary>
    /// The average number of yards per punt by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntAverage")]
    public double? PuntAverage { get; init; }

    /// <summary>
    /// Total field goals attempted by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsAttempted")]
    public double? FieldGoalsAttempted { get; init; }

    /// <summary>
    /// Total field goals made by the player in game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade")]
    public double? FieldGoalsMade { get; init; }

    /// <summary>
    /// Longest field goal made by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsLongestMade")]
    public double? FieldGoalsLongestMade { get; init; }

    /// <summary>
    /// Total extra points made by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsMade")]
    public double? ExtraPointsMade { get; init; }

    /// <summary>
    /// Total successful two point conversion passes by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionPasses")]
    public double? TwoPointConversionPasses { get; init; }

    /// <summary>
    /// Total successful two point conversion rushes by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionRuns")]
    public double? TwoPointConversionRuns { get; init; }

    /// <summary>
    /// Total successful two point conversion receptions by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReceptions")]
    public double? TwoPointConversionReceptions { get; init; }

    /// <summary>
    /// Fantasy points scored based on basic fantasy scoring system by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPoints")]
    public double? FantasyPoints { get; init; }

    /// <summary>
    /// This field is expected to be NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsPPR")]
    public double? FantasyPointsPpr { get; init; }

    /// <summary>
    /// Total percentage of receiving targets that were receptions by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceptionPercentage")]
    public double? ReceptionPercentage { get; init; }

    /// <summary>
    /// Average receiving yards per target by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReceivingYardsPerTarget")]
    public double? ReceivingYardsPerTarget { get; init; }

    /// <summary>
    /// Total tackles (solo &amp; assisted) by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tackles")]
    public double? Tackles { get; init; }

    /// <summary>
    /// Total offensive touchdowns scored by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveTouchdowns")]
    public double? OffensiveTouchdowns { get; init; }

    /// <summary>
    /// Total defensive touchdowns scored by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveTouchdowns")]
    public double? DefensiveTouchdowns { get; init; }

    /// <summary>
    /// Total special teams touchdowns scored by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsTouchdowns")]
    public double? SpecialTeamsTouchdowns { get; init; }

    /// <summary>
    /// Total touchdowns scored by the player in the game (excludes passing touchdowns)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Touchdowns")]
    public double? Touchdowns { get; init; }

    /// <summary>
    /// The player's fantasy football position. Possible values: QB; RB; WR; TE; DL; LB; DB; K; P; OL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPosition")]
    public string? FantasyPosition { get; init; }

    /// <summary>
    /// Total field goal attempts made by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalPercentage")]
    public double? FieldGoalPercentage { get; init; }

    /// <summary>
    /// Unique ID of PlayerGame record (subject to change, although it very rarely does).  For a static ID, use a combination of GameKey and PlayerID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGameID")]
    public int? PlayerGameId { get; init; }

    /// <summary>
    /// Total own fumble recoveries by the player in the game. Note: this fumble doesn't result in a turnover - the fumbling team recovers the fumble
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
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntReturnFairCatches")]
    public double? PuntReturnFairCatches { get; init; }

    /// <summary>
    /// Total punts that resulted in touchbacks by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntTouchbacks")]
    public double? PuntTouchbacks { get; init; }

    /// <summary>
    /// Total punts downed inside the 20 yard line by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntInside20")]
    public double? PuntInside20 { get; init; }

    /// <summary>
    /// The average net yards per punt by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntNetAverage")]
    public double? PuntNetAverage { get; init; }

    /// <summary>
    /// Total extra point kicks attempted by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsAttempted")]
    public double? ExtraPointsAttempted { get; init; }

    /// <summary>
    /// Total blocked kick recovery return touchdowns for the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnTouchdowns")]
    public double? BlockedKickReturnTouchdowns { get; init; }

    /// <summary>
    /// Total field goal return touchdowns by the player in the game. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnTouchdowns")]
    public double? FieldGoalReturnTouchdowns { get; init; }

    /// <summary>
    /// Total defensive safeties scored by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Safeties")]
    public double? Safeties { get; init; }

    /// <summary>
    /// Total field goals by the player that were blocked in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsHadBlocked")]
    public double? FieldGoalsHadBlocked { get; init; }

    /// <summary>
    /// Total punts by the player that were blocked in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntsHadBlocked")]
    public double? PuntsHadBlocked { get; init; }

    /// <summary>
    /// Total extra point kick attempts by the player that were blocked in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExtraPointsHadBlocked")]
    public double? ExtraPointsHadBlocked { get; init; }

    /// <summary>
    /// The longest punt by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PuntLong")]
    public double? PuntLong { get; init; }

    /// <summary>
    /// Total blocked kick recovery return yards for the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockedKickReturnYards")]
    public double? BlockedKickReturnYards { get; init; }

    /// <summary>
    /// Total field goal return yards by the player in the game. Note: This field excludes blocked field goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalReturnYards")]
    public double? FieldGoalReturnYards { get; init; }

    /// <summary>
    /// The net yards of the punts by the player in the game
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
    /// The playing surface of the stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayingSurface")]
    public string? PlayingSurface { get; init; }

    /// <summary>
    /// Whether the game is over (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsGameOver")]
    public bool? IsGameOver { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SafetiesAllowed")]
    public double? SafetiesAllowed { get; init; }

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
    /// The player's salary for FanDuel daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelSalary")]
    public int? FanDuelSalary { get; init; }

    /// <summary>
    /// The player's salary for DraftKings daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsSalary")]
    public int? DraftKingsSalary { get; init; }

    /// <summary>
    /// The player's salary as calculated by SportsDataIO (formerly known as FantasyData).  Based on the same salary cap as DraftKings contests ($50,000).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDataSalary")]
    public int? FantasyDataSalary { get; init; }

    /// <summary>
    /// Total snaps this player played on offense in the game. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveSnapsPlayed")]
    public int? OffensiveSnapsPlayed { get; init; }

    /// <summary>
    /// Total snaps this player played on defense in the game. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveSnapsPlayed")]
    public int? DefensiveSnapsPlayed { get; init; }

    /// <summary>
    /// Total snaps this player played on special teams in the game. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsSnapsPlayed")]
    public int? SpecialTeamsSnapsPlayed { get; init; }

    /// <summary>
    /// Total offensive snaps this player's team played in the game. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveTeamSnaps")]
    public int? OffensiveTeamSnaps { get; init; }

    /// <summary>
    /// Total defensive snaps this player's team played in the game. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveTeamSnaps")]
    public int? DefensiveTeamSnaps { get; init; }

    /// <summary>
    /// Total special teams snaps this player's team played in the game. Note: Snap counts are available the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsTeamSnaps")]
    public int? SpecialTeamsTeamSnaps { get; init; }

    /// <summary>
    /// The player's salary for Victiv daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VictivSalary")]
    public int? VictivSalary { get; init; }

    /// <summary>
    /// Total successful two point conversion returns by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TwoPointConversionReturns")]
    public double? TwoPointConversionReturns { get; init; }

    /// <summary>
    /// Fantasy points based on FanDuel's scoring system by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFanDuel")]
    public double? FantasyPointsFanDuel { get; init; }

    /// <summary>
    /// Total field goals of 0 to 19 yards made by the player in game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade0to19")]
    public double? FieldGoalsMade0To19 { get; init; }

    /// <summary>
    /// Total field goals of 20 to 29 yards made by the player in game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade20to29")]
    public double? FieldGoalsMade20To29 { get; init; }

    /// <summary>
    /// Total field goals of 30 to 39 yards made by the player in game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade30to39")]
    public double? FieldGoalsMade30To39 { get; init; }

    /// <summary>
    /// Total field goals of 40 to 49 yards made by the player in game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade40to49")]
    public double? FieldGoalsMade40To49 { get; init; }

    /// <summary>
    /// Total field goals of 50+ yards made by the player in game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldGoalsMade50Plus")]
    public double? FieldGoalsMade50Plus { get; init; }

    /// <summary>
    /// Fantasy points based on DraftKings' scoring system by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// The player's salary for Yahoo daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooSalary")]
    public int? YahooSalary { get; init; }

    /// <summary>
    /// Fantasy points based on Yahoo's daily fantasy scoring system by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsYahoo")]
    public double? FantasyPointsYahoo { get; init; }

    /// <summary>
    /// The player's current injury status; in the form of likelihood that player plays (Probable; Questionable; Doubtful; Out)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStatus")]
    public string? InjuryStatus { get; init; }

    /// <summary>
    /// The body part that is injured for the player (Knee; Groin; Calf; Hamstring; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryBodyPart")]
    public string? InjuryBodyPart { get; init; }

    /// <summary>
    /// The day that the player's injury started or was first discovered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStartDate")]
    public string? InjuryStartDate { get; init; }

    /// <summary>
    /// A brief description of the player's injury and expected availability
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryNotes")]
    public string? InjuryNotes { get; init; }

    /// <summary>
    /// The player's eligible position in FanDuel's daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelPosition")]
    public string? FanDuelPosition { get; init; }

    /// <summary>
    /// The player's eligible position in DraftKings' daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsPosition")]
    public string? DraftKingsPosition { get; init; }

    /// <summary>
    /// The player's eligible position in Yahoo's daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooPosition")]
    public string? YahooPosition { get; init; }

    /// <summary>
    /// The ranking of the player's opponent with regards to fantasy points allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRank")]
    public int? OpponentRank { get; init; }

    /// <summary>
    /// The ranking of the player's opponent by position with regards to fantasy points allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPositionRank")]
    public int? OpponentPositionRank { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryPractice")]
    public string? InjuryPractice { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryPracticeDescription")]
    public string? InjuryPracticeDescription { get; init; }

    /// <summary>
    /// Whether the player has been declared inactive. This value is updated in the hours leading up to game start time; as teams announce their inactive players.  Note: This is only updated for offensive skill position players (QB; RB; WR; TE)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeclaredInactive")]
    public bool? DeclaredInactive { get; init; }

    /// <summary>
    /// The player's salary for FantasyDraft daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftSalary")]
    public int? FantasyDraftSalary { get; init; }

    /// <summary>
    /// The player's eligible position in FantasyDraft's daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftPosition")]
    public string? FantasyDraftPosition { get; init; }

    /// <summary>
    /// The unique ID of the team that the player is on. Note: if the player is a free agent; this field is NULL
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
    /// A globally unique ID for this opposing team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalOpponentID")]
    public int? GlobalOpponentId { get; init; }

    /// <summary>
    /// Unique ID of the score/game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreID")]
    public int? ScoreId { get; init; }

    /// <summary>
    /// This field is no longer in use and will return null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFantasyDraft")]
    public double? FantasyPointsFantasyDraft { get; init; }

    /// <summary>
    /// The details of the scoring plays this player recorded in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringDetails")]
    public IReadOnlyList<ScoringDetail>? ScoringDetails { get; init; }

    /// <summary>
    /// This field is deprecated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveFumbleRecoveryTouchdowns")]
    public double? OffensiveFumbleRecoveryTouchdowns { get; init; }

    /// <summary>
    /// Whether snap count fields are confirmed (true/false). Note: This takes place the morning after the game.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapCountsConfirmed")]
    public bool? SnapCountsConfirmed { get; init; }

    /// <summary>
    /// Time of last update (in US Eastern time). Note: this does not indicate that stats changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlayerGameProjection? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GameKey.ValueEquals(other.GameKey)
            && PlayerId.ValueEquals(other.PlayerId)
            && SeasonType.ValueEquals(other.SeasonType)
            && Season.ValueEquals(other.Season)
            && GameDate.ValueEquals(other.GameDate)
            && Week.ValueEquals(other.Week)
            && Team.ValueEquals(other.Team)
            && Opponent.ValueEquals(other.Opponent)
            && HomeOrAway.ValueEquals(other.HomeOrAway)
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
            && PlayerGameId.ValueEquals(other.PlayerGameId)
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
            && PlayingSurface.ValueEquals(other.PlayingSurface)
            && IsGameOver.ValueEquals(other.IsGameOver)
            && SafetiesAllowed.ValueEquals(other.SafetiesAllowed)
            && Stadium.ValueEquals(other.Stadium)
            && Temperature.ValueEquals(other.Temperature)
            && Humidity.ValueEquals(other.Humidity)
            && WindSpeed.ValueEquals(other.WindSpeed)
            && FanDuelSalary.ValueEquals(other.FanDuelSalary)
            && DraftKingsSalary.ValueEquals(other.DraftKingsSalary)
            && FantasyDataSalary.ValueEquals(other.FantasyDataSalary)
            && OffensiveSnapsPlayed.ValueEquals(other.OffensiveSnapsPlayed)
            && DefensiveSnapsPlayed.ValueEquals(other.DefensiveSnapsPlayed)
            && SpecialTeamsSnapsPlayed.ValueEquals(other.SpecialTeamsSnapsPlayed)
            && OffensiveTeamSnaps.ValueEquals(other.OffensiveTeamSnaps)
            && DefensiveTeamSnaps.ValueEquals(other.DefensiveTeamSnaps)
            && SpecialTeamsTeamSnaps.ValueEquals(other.SpecialTeamsTeamSnaps)
            && VictivSalary.ValueEquals(other.VictivSalary)
            && TwoPointConversionReturns.ValueEquals(other.TwoPointConversionReturns)
            && FantasyPointsFanDuel.ValueEquals(other.FantasyPointsFanDuel)
            && FieldGoalsMade0To19.ValueEquals(other.FieldGoalsMade0To19)
            && FieldGoalsMade20To29.ValueEquals(other.FieldGoalsMade20To29)
            && FieldGoalsMade30To39.ValueEquals(other.FieldGoalsMade30To39)
            && FieldGoalsMade40To49.ValueEquals(other.FieldGoalsMade40To49)
            && FieldGoalsMade50Plus.ValueEquals(other.FieldGoalsMade50Plus)
            && FantasyPointsDraftKings.ValueEquals(other.FantasyPointsDraftKings)
            && YahooSalary.ValueEquals(other.YahooSalary)
            && FantasyPointsYahoo.ValueEquals(other.FantasyPointsYahoo)
            && InjuryStatus.ValueEquals(other.InjuryStatus)
            && InjuryBodyPart.ValueEquals(other.InjuryBodyPart)
            && InjuryStartDate.ValueEquals(other.InjuryStartDate)
            && InjuryNotes.ValueEquals(other.InjuryNotes)
            && FanDuelPosition.ValueEquals(other.FanDuelPosition)
            && DraftKingsPosition.ValueEquals(other.DraftKingsPosition)
            && YahooPosition.ValueEquals(other.YahooPosition)
            && OpponentRank.ValueEquals(other.OpponentRank)
            && OpponentPositionRank.ValueEquals(other.OpponentPositionRank)
            && InjuryPractice.ValueEquals(other.InjuryPractice)
            && InjuryPracticeDescription.ValueEquals(other.InjuryPracticeDescription)
            && DeclaredInactive.ValueEquals(other.DeclaredInactive)
            && FantasyDraftSalary.ValueEquals(other.FantasyDraftSalary)
            && FantasyDraftPosition.ValueEquals(other.FantasyDraftPosition)
            && TeamId.ValueEquals(other.TeamId)
            && OpponentId.ValueEquals(other.OpponentId)
            && Day.ValueEquals(other.Day)
            && DateTime.ValueEquals(other.DateTime)
            && GlobalGameId.ValueEquals(other.GlobalGameId)
            && GlobalTeamId.ValueEquals(other.GlobalTeamId)
            && GlobalOpponentId.ValueEquals(other.GlobalOpponentId)
            && ScoreId.ValueEquals(other.ScoreId)
            && FantasyPointsFantasyDraft.ValueEquals(other.FantasyPointsFantasyDraft)
            && ScoringDetails.ValueEquals(other.ScoringDetails)
            && OffensiveFumbleRecoveryTouchdowns.ValueEquals(other.OffensiveFumbleRecoveryTouchdowns)
            && SnapCountsConfirmed.ValueEquals(other.SnapCountsConfirmed)
            && Updated.ValueEquals(other.Updated)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GameKey);
        hash.AddValue(PlayerId);
        hash.AddValue(SeasonType);
        hash.AddValue(Season);
        hash.AddValue(GameDate);
        hash.AddValue(Week);
        hash.AddValue(Team);
        hash.AddValue(Opponent);
        hash.AddValue(HomeOrAway);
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
        hash.AddValue(PlayerGameId);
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
        hash.AddValue(PlayingSurface);
        hash.AddValue(IsGameOver);
        hash.AddValue(SafetiesAllowed);
        hash.AddValue(Stadium);
        hash.AddValue(Temperature);
        hash.AddValue(Humidity);
        hash.AddValue(WindSpeed);
        hash.AddValue(FanDuelSalary);
        hash.AddValue(DraftKingsSalary);
        hash.AddValue(FantasyDataSalary);
        hash.AddValue(OffensiveSnapsPlayed);
        hash.AddValue(DefensiveSnapsPlayed);
        hash.AddValue(SpecialTeamsSnapsPlayed);
        hash.AddValue(OffensiveTeamSnaps);
        hash.AddValue(DefensiveTeamSnaps);
        hash.AddValue(SpecialTeamsTeamSnaps);
        hash.AddValue(VictivSalary);
        hash.AddValue(TwoPointConversionReturns);
        hash.AddValue(FantasyPointsFanDuel);
        hash.AddValue(FieldGoalsMade0To19);
        hash.AddValue(FieldGoalsMade20To29);
        hash.AddValue(FieldGoalsMade30To39);
        hash.AddValue(FieldGoalsMade40To49);
        hash.AddValue(FieldGoalsMade50Plus);
        hash.AddValue(FantasyPointsDraftKings);
        hash.AddValue(YahooSalary);
        hash.AddValue(FantasyPointsYahoo);
        hash.AddValue(InjuryStatus);
        hash.AddValue(InjuryBodyPart);
        hash.AddValue(InjuryStartDate);
        hash.AddValue(InjuryNotes);
        hash.AddValue(FanDuelPosition);
        hash.AddValue(DraftKingsPosition);
        hash.AddValue(YahooPosition);
        hash.AddValue(OpponentRank);
        hash.AddValue(OpponentPositionRank);
        hash.AddValue(InjuryPractice);
        hash.AddValue(InjuryPracticeDescription);
        hash.AddValue(DeclaredInactive);
        hash.AddValue(FantasyDraftSalary);
        hash.AddValue(FantasyDraftPosition);
        hash.AddValue(TeamId);
        hash.AddValue(OpponentId);
        hash.AddValue(Day);
        hash.AddValue(DateTime);
        hash.AddValue(GlobalGameId);
        hash.AddValue(GlobalTeamId);
        hash.AddValue(GlobalOpponentId);
        hash.AddValue(ScoreId);
        hash.AddValue(FantasyPointsFantasyDraft);
        hash.AddValue(ScoringDetails);
        hash.AddValue(OffensiveFumbleRecoveryTouchdowns);
        hash.AddValue(SnapCountsConfirmed);
        hash.AddValue(Updated);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
