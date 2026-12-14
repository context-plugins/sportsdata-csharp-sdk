using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record ScoreBasicNbaApi
{
    /// <summary>
    /// The date and time that the game ended in US Eastern Time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameEndDateTime")]
    public string? GameEndDateTime { get; init; }

    /// <summary>
    /// Contains relevant series data for playoff series only - HomeTeamWins, AwayTeamWins, GameNumber, and MaxLength
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeriesInfo")]
    public SeriesVariantKrsnqy? SeriesInfo { get; init; }

    /// <summary>
    /// Total number of points the away team scored in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScore2")]
    public int? AwayTeamScore2 { get; init; }

    /// <summary>
    /// Total number of points the home team scored in this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScore2")]
    public int? HomeTeamScore2 { get; init; }

    /// <summary>
    /// The unique ID of this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The NBA season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=AllStar; 6=Exhibition).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// Indicates the game's status. Possible values include: Scheduled, InProgress, Final, F/OT, Suspended, Postponed, Delayed, Canceled, Forfeit, NotNecessary
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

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
    /// The abbreviation [Key] of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeam")]
    public string? AwayTeam { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeam")]
    public string? HomeTeam { get; init; }

    /// <summary>
    /// The unique ID of the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamID")]
    public int? AwayTeamId { get; init; }

    /// <summary>
    /// The unique ID of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamID")]
    public int? HomeTeamId { get; init; }

    /// <summary>
    /// The unique ID of the stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StadiumID")]
    public int? StadiumId { get; init; }

    /// <summary>
    /// Total number of points the away team scored in the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamScore")]
    public int? AwayTeamScore { get; init; }

    /// <summary>
    /// Total number of points the home team scored in this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamScore")]
    public int? HomeTeamScore { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (US Eastern Time).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// A globally unique ID for this game. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalGameID")]
    public int? GlobalGameId { get; init; }

    /// <summary>
    /// A globally unique ID for the away team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalAwayTeamID")]
    public int? GlobalAwayTeamId { get; init; }

    /// <summary>
    /// A globally unique ID for the home team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalHomeTeamID")]
    public int? GlobalHomeTeamId { get; init; }

    /// <summary>
    /// Indicates whether the game is over and the final score has been verified and closed out. Note: it is recommend for bet resulting to use IsClosed = True rather than simply Final game status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsClosed")]
    public bool? IsClosed { get; init; }

    /// <summary>
    /// Indicates whether this game is played in a neutral venue or not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NeutralVenue")]
    public bool? NeutralVenue { get; init; }

    /// <summary>
    /// The date and time of the game in UTC
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTimeUTC")]
    public string? DateTimeUtc { get; init; }

    /// <summary>
    /// The date and time that the game ended in US Eastern Time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameEndDateTIme")]
    public string? GameEndDateTIme { get; init; }

    /// <summary>
    /// The GameID of the originally scheduled, postponed game, that this game was rescheduled from. This only pertains to games that are scheduled as "make up" games.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RescheduledFromGameID")]
    public int? RescheduledFromGameId { get; init; }

    /// <summary>
    /// The GameID of the game that was rescheduled from this game. This only pertains to postponed games that require rescheduling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RescheduledGameID")]
    public int? RescheduledGameId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
