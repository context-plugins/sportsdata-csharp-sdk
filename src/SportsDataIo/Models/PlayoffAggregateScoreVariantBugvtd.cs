using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// Aggregate scoring information for 2-leg/home-and-home games (i.e. Champions League Round of 16). Team A is determined by the first legs home team.
/// </summary>
public record PlayoffAggregateScoreVariantBugvtd
{
    /// <summary>
    /// The TeamID of Team A. Note: Team A is determined by the home team in the first leg, and remains set through the life of the record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamA_Id")]
    public int? TeamAId { get; init; }

    /// <summary>
    /// The score, on aggregate, of Team A in the matchup. Note: Team A is determined by the home team in the first leg, and remains set through the life of the record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamA_AggregateScore")]
    public int? TeamAAggregateScore { get; init; }

    /// <summary>
    /// The TeamID of Team B. Note: Team B is determined by the away team in the first leg, and remains set through the life of the record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamB_Id")]
    public int? TeamBId { get; init; }

    /// <summary>
    /// The score, on aggregate, of Team B in the matchup. Note: Team B is determined by the away team in the first leg, and remains set through the life of the record
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamB_AggregateScore")]
    public int? TeamBAggregateScore { get; init; }

    /// <summary>
    /// The ID of the team that wins the home-and-home matchup
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WinningTeamId")]
    public int? WinningTeamId { get; init; }

    /// <summary>
    /// Date and time the record was created (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The timestamp of when the record was last updated (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
