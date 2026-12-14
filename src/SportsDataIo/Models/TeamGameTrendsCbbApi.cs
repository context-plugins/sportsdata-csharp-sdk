using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamGameTrendsCbbApi
{
    /// <summary>
    /// The range in which the trend shows data for (e.g. Last 5 games; Last 10 games; Last 5 home games; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public string? Scope { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The unique ID of the opponent team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpponentID")]
    public int? OpponentId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the opponent team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Opponent")]
    public string? Opponent { get; init; }

    /// <summary>
    /// The total number of wins by the team relating to the scope (conference &amp; non-conference)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// The total number of losses by the team relating to the scope (conference &amp; non-conference)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// The total number of ties by the team relating to the scope (conference &amp; non-conference)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ties")]
    public int? Ties { get; init; }

    /// <summary>
    /// How many games the given team has covered the spread in relating to the scope of the search
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WinsAgainstTheSpread")]
    public int? WinsAgainstTheSpread { get; init; }

    /// <summary>
    /// The total number of losses against the point spread by the team relating to the scope (conference &amp; non-conference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LossesAgainstTheSpread")]
    public int? LossesAgainstTheSpread { get; init; }

    /// <summary>
    /// The amount of times a given team's final score of their game has pushed the point spread (a push is neither a win nor a loss)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PushesAgainstTheSpread")]
    public int? PushesAgainstTheSpread { get; init; }

    /// <summary>
    /// The amount of times a given team's final score of their game has gone over the point total (Over/Under) relating to the scope
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Overs")]
    public int? Overs { get; init; }

    /// <summary>
    /// Amount of times the total score goes under the OverUnder
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unders")]
    public int? Unders { get; init; }

    /// <summary>
    /// The amount of times a given team's final score of their game has pushed the total points line (a push is neither a win nor a loss)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OverUnderPushes")]
    public int? OverUnderPushes { get; init; }

    /// <summary>
    /// The average points per game scored by the given team over a certain scope (Last 3 Games, Last 5 Games, Last 10 Games, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageScore")]
    public double? AverageScore { get; init; }

    /// <summary>
    /// The average points per game scored by the opposing teams of a given team over a certain scope (Last 3 Games, Last 5 Games, Last 10 Games, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AverageOpponentScore")]
    public double? AverageOpponentScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
