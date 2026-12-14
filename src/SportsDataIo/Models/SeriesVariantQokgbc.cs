using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// Contains relevant series data for postseason series only - HomeTeamWins; AwayTeamWins; GameNumber; and MaxLength
/// </summary>
public record SeriesVariantQokgbc
{
    /// <summary>
    /// Number of wins by the home team on in the series. Note: this is for postseason series only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamWins")]
    public int? HomeTeamWins { get; init; }

    /// <summary>
    /// Number of wins by the away team in the series. Note: This is for postseason series only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamWins")]
    public int? AwayTeamWins { get; init; }

    /// <summary>
    /// Game number in series. Note: this applies to postseason series only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameNumber")]
    public int? GameNumber { get; init; }

    /// <summary>
    /// Maximum number of games in the series. Note: this is for postseason series only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxLength")]
    public int? MaxLength { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
