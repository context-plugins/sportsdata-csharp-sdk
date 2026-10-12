using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Inning
{
    /// <summary>
    /// The unique ID of this specific inning
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningID")]
    public int? InningId { get; init; }

    /// <summary>
    /// The unique ID of the game tied to this Inning
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The current inning number of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningNumber")]
    public int? InningNumber { get; init; }

    /// <summary>
    /// Number of runs scored by the away team in the specific inning
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamRuns")]
    public int? AwayTeamRuns { get; init; }

    /// <summary>
    /// Number of runs scored by the home team in the specific inning
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamRuns")]
    public int? HomeTeamRuns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
