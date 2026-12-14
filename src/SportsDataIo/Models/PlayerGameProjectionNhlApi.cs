using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerGameProjectionNhlApi
{
    /// <summary>
    /// The unique ID of the stat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatID")]
    public int? StatId { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 5=AllStar; 6=Exhibition)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The NHL season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The player's full name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The player's primary position. Possible values: C; RW; LW; D; or G
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

    /// <summary>
    /// The player's salary as calculated by SportsDataIO (formerly known as FantasyData). Based on the same salary cap as DraftKings contests ($50,000)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDataSalary")]
    public int? FantasyDataSalary { get; init; }

    /// <summary>
    /// The player's salary for FanDuel daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelSalary")]
    public int? FanDuelSalary { get; init; }

    /// <summary>
    /// The player's salary for DraftKings daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsSalary")]
    public int? DraftKingsSalary { get; init; }

    /// <summary>
    /// The player's salary for Yahoo daily fantasy contests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooSalary")]
    public int? YahooSalary { get; init; }

    /// <summary>
    /// The player's current injury status; in the form of likelihood that player plays. Possible values: Probable; Questionable; Doubtful; Out
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStatus")]
    public string? InjuryStatus { get; init; }

    /// <summary>
    /// The body part that is injured for the player (Knee; Groin; Calf; Upper-body; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryBodyPart")]
    public string? InjuryBodyPart { get; init; }

    /// <summary>
    /// The day that the injury started or was first discovered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryStartDate")]
    public string? InjuryStartDate { get; init; }

    /// <summary>
    /// Brief description of the player's injury and expected availability
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InjuryNotes")]
    public string? InjuryNotes { get; init; }

    /// <summary>
    /// The player's eligible position in FanDuel's daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FanDuelPosition")]
    public string? FanDuelPosition { get; init; }

    /// <summary>
    /// The player's eligible position in DraftKings' daily fantasy sports platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DraftKingsPosition")]
    public string? DraftKingsPosition { get; init; }

    /// <summary>
    /// The player's eligible position in Yahoo's daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YahooPosition")]
    public string? YahooPosition { get; init; }

    /// <summary>
    /// The ranking of the player's opponent with regards to fantasy points allowed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentRank")]
    public int? OpponentRank { get; init; }

    /// <summary>
    /// The ranking of the player's opponent by position with regards to fantasy points allowed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentPositionRank")]
    public int? OpponentPositionRank { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The player's salary for FantasyDraft daily fantasy contests
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftSalary")]
    public int? FantasyDraftSalary { get; init; }

    /// <summary>
    /// The player's eligible position in Fantasy Drafts daily fantasy sports platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDraftPosition")]
    public string? FantasyDraftPosition { get; init; }

    /// <summary>
    /// The number of minutes played at even strength by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvenStrengthMinutes")]
    public int? EvenStrengthMinutes { get; init; }

    /// <summary>
    /// The number of seconds played at even strength by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvenStrengthSeconds")]
    public int? EvenStrengthSeconds { get; init; }

    /// <summary>
    /// Total minutes played by the player on the power play in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerPlayMinutes")]
    public int? PowerPlayMinutes { get; init; }

    /// <summary>
    /// The number of seconds (remainder after minutes) played on a Power Play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerPlaySeconds")]
    public int? PowerPlaySeconds { get; init; }

    /// <summary>
    /// The number of minutes played short handed by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortHandedMinutes")]
    public int? ShortHandedMinutes { get; init; }

    /// <summary>
    /// The number of seconds (remainder after minutes) played short handed by the player in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortHandedSeconds")]
    public int? ShortHandedSeconds { get; init; }

    /// <summary>
    /// Total points for the player in the game. Note: points are calculated by adding up a player's goals and assists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Points")]
    public double? Points { get; init; }

    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The unique ID of the team's opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentID")]
    public int? OpponentId { get; init; }

    /// <summary>
    /// The name of the opponent
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Opponent")]
    public string? Opponent { get; init; }

    /// <summary>
    /// The day of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The date and time of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// Whether the team is home or away
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeOrAway")]
    public string? HomeOrAway { get; init; }

    /// <summary>
    /// Whether the game is over (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsGameOver")]
    public bool? IsGameOver { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameID")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for this opponent. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalOpponentID")]
    public int? GlobalOpponentId { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (US Eastern Time).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The number of games played.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Games")]
    public int? Games { get; init; }

    /// <summary>
    /// Total fantasy points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPoints")]
    public double? FantasyPoints { get; init; }

    /// <summary>
    /// Total FanDuel daily fantasy points scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFanDuel")]
    public double? FantasyPointsFanDuel { get; init; }

    /// <summary>
    /// Total DraftKings daily fantasy points scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsDraftKings")]
    public double? FantasyPointsDraftKings { get; init; }

    /// <summary>
    /// Total Yahoo daily fantasy points scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsYahoo")]
    public double? FantasyPointsYahoo { get; init; }

    /// <summary>
    /// Total number of minutes played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Minutes")]
    public int? Minutes { get; init; }

    /// <summary>
    /// Total number of seconds played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Seconds")]
    public int? Seconds { get; init; }

    /// <summary>
    /// Total number of goals scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Goals")]
    public double? Goals { get; init; }

    /// <summary>
    /// Total number of assists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Assists")]
    public double? Assists { get; init; }

    /// <summary>
    /// Total number of shots on goal
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShotsOnGoal")]
    public double? ShotsOnGoal { get; init; }

    /// <summary>
    /// Total number of power play goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerPlayGoals")]
    public double? PowerPlayGoals { get; init; }

    /// <summary>
    /// Total number of short handed goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortHandedGoals")]
    public double? ShortHandedGoals { get; init; }

    /// <summary>
    /// Total number of empty net goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EmptyNetGoals")]
    public double? EmptyNetGoals { get; init; }

    /// <summary>
    /// Total number of power play assists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerPlayAssists")]
    public double? PowerPlayAssists { get; init; }

    /// <summary>
    /// Total number of short handed assists
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortHandedAssists")]
    public double? ShortHandedAssists { get; init; }

    /// <summary>
    /// Total number of hat tricks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HatTricks")]
    public double? HatTricks { get; init; }

    /// <summary>
    /// Total number of shootout goals
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShootoutGoals")]
    public double? ShootoutGoals { get; init; }

    /// <summary>
    /// Total plus minus
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlusMinus")]
    public double? PlusMinus { get; init; }

    /// <summary>
    /// Total pentalty minutes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyMinutes")]
    public double? PenaltyMinutes { get; init; }

    /// <summary>
    /// Total blocked shots
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Blocks")]
    public double? Blocks { get; init; }

    /// <summary>
    /// Total hits
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hits")]
    public double? Hits { get; init; }

    /// <summary>
    /// Total takeaways
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Takeaways")]
    public double? Takeaways { get; init; }

    /// <summary>
    /// Total giveaways
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Giveaways")]
    public double? Giveaways { get; init; }

    /// <summary>
    /// Total faceoffs won
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FaceoffsWon")]
    public double? FaceoffsWon { get; init; }

    /// <summary>
    /// Total faceoffs lost
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FaceoffsLost")]
    public double? FaceoffsLost { get; init; }

    /// <summary>
    /// Total shifts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Shifts")]
    public double? Shifts { get; init; }

    /// <summary>
    /// Total goaltending minutes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingMinutes")]
    public int? GoaltendingMinutes { get; init; }

    /// <summary>
    /// Total goaltending seconds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingSeconds")]
    public int? GoaltendingSeconds { get; init; }

    /// <summary>
    /// Total goaltending shots against
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingShotsAgainst")]
    public double? GoaltendingShotsAgainst { get; init; }

    /// <summary>
    /// Total goaltending goals against
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingGoalsAgainst")]
    public double? GoaltendingGoalsAgainst { get; init; }

    /// <summary>
    /// Total goaltending saves
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingSaves")]
    public double? GoaltendingSaves { get; init; }

    /// <summary>
    /// Total goaltending wins
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingWins")]
    public double? GoaltendingWins { get; init; }

    /// <summary>
    /// Total goaltendings losses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingLosses")]
    public double? GoaltendingLosses { get; init; }

    /// <summary>
    /// Total goaltendings shutouts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingShutouts")]
    public double? GoaltendingShutouts { get; init; }

    /// <summary>
    /// Total games started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Started")]
    public int? Started { get; init; }

    /// <summary>
    /// Total bench pentalty minutes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BenchPenaltyMinutes")]
    public double? BenchPenaltyMinutes { get; init; }

    /// <summary>
    /// Total goaltending overtime losses
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoaltendingOvertimeLosses")]
    public double? GoaltendingOvertimeLosses { get; init; }

    /// <summary>
    /// Total FantasyDraft daily fantasy points scored
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyPointsFantasyDraft")]
    public double? FantasyPointsFantasyDraft { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
