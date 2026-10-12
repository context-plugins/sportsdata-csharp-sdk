using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Timeframe
{
    /// <summary>
    /// The season type of the timeframe (1=Regular Season, 2=Preseason, 3=Postseason, 4=Offseason, 5=All-Star)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The league year of the timeframe (this gets incremented on the first day of the league year during free agency)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The week of the timeframe (regular season: 1 to 18; preseason: 0 to 4; postseason: 1 to4; offseason=NULL). Note: seasons after 2021 will have only 3 preseason weeks
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Week")]
    public int? Week { get; init; }

    /// <summary>
    /// The friendly name of the Timeframe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The shorter name of the Timeframe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortName")]
    public string? ShortName { get; init; }

    /// <summary>
    /// The start date/time of this Timeframe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public string? StartDate { get; init; }

    /// <summary>
    /// The end date and time of the timeframe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public string? EndDate { get; init; }

    /// <summary>
    /// The start date/time of the first game of the Timeframe (if no games then returns the StartDate)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstGameStart")]
    public string? FirstGameStart { get; init; }

    /// <summary>
    /// The end date/time of the first game of the Timeframe (if no games then returns the EndDate)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstGameEnd")]
    public string? FirstGameEnd { get; init; }

    /// <summary>
    /// The end date/time of the last game of the Timeframe (if no games then returns the EndDate)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastGameEnd")]
    public string? LastGameEnd { get; init; }

    /// <summary>
    /// Whether there are any games in this Timeframe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasGames")]
    public bool? HasGames { get; init; }

    /// <summary>
    /// Whether this Timeframe has started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasStarted")]
    public bool? HasStarted { get; init; }

    /// <summary>
    /// Whether this Timeframe has ended
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasEnded")]
    public bool? HasEnded { get; init; }

    /// <summary>
    /// Whether the first game has started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasFirstGameStarted")]
    public bool? HasFirstGameStarted { get; init; }

    /// <summary>
    /// Whether the first game has ended
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasFirstGameEnded")]
    public bool? HasFirstGameEnded { get; init; }

    /// <summary>
    /// Whether the last game has ended
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HasLastGameEnded")]
    public bool? HasLastGameEnded { get; init; }

    /// <summary>
    /// The value of the Season parameter used to pass into the API
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiSeason")]
    public string? ApiSeason { get; init; }

    /// <summary>
    /// The value of the Week parameter used to pass into the API
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiWeek")]
    public string? ApiWeek { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
