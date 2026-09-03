using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// Contains relevant series data for postseason series only - HomeTeamWins; AwayTeamWins; GameNumber; and MaxLength, Contains relevant series data for playoff series only - HomeTeamWins, AwayTeamWins, GameNumber, and MaxLength, Contains relevant series data for playoff series only - HomeTeamWins, AwayTeamWins, GameNumber, and MaxLength
/// </summary>
public record Series
{
    /// <summary>
    /// Total number of wins by the home team in the series
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamWins")]
    public int? HomeTeamWins { get; init; }

    /// <summary>
    /// Total wins in the series by the away team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamWins")]
    public int? AwayTeamWins { get; init; }

    /// <summary>
    /// The game number in the series
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameNumber")]
    public int? GameNumber { get; init; }

    /// <summary>
    /// The maximum number of games that can be played in a series
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxLength")]
    public int? MaxLength { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
