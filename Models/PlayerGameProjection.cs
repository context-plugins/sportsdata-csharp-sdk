using System.Collections.Generic;
using System.Text.Json.Serialization;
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
}
