using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Penalty
{
    /// <summary>
    /// The unique ID of this penalty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyID")]
    public int? PenaltyId { get; init; }

    /// <summary>
    /// The unique ID of the period during which this penalty occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeriodID")]
    public int? PeriodId { get; init; }

    /// <summary>
    /// The sequence/order that this penalty happened
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sequence")]
    public int? Sequence { get; init; }

    /// <summary>
    /// Number of minutes that have passed in the current period.  NOTE: this field name might be misleading as it actually represents the game clock minutes which are the number of minutes that have already passed in the period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingMinutes")]
    public int? TimeRemainingMinutes { get; init; }

    /// <summary>
    /// Number of seconds that have passed in the current period.  NOTE: this field name might be misleading as it actually represents the game clock seconds which are the number of minutes that have already passed in the period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingSeconds")]
    public int? TimeRemainingSeconds { get; init; }

    /// <summary>
    /// The description of the penalty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Total minutes the penalty lasts
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenaltyMinutes")]
    public int? PenaltyMinutes { get; init; }

    /// <summary>
    /// The TeamID of the team who committed the penalty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenalizedTeamID")]
    public int? PenalizedTeamId { get; init; }

    /// <summary>
    /// The PlayerID of the player who committed the penalty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PenalizedPlayerID")]
    public int? PenalizedPlayerId { get; init; }

    /// <summary>
    /// The TeamID of the player/team that drew the penalty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DrawnByTeamID")]
    public int? DrawnByTeamId { get; init; }

    /// <summary>
    /// The PlayerID of the player who drew the penalty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DrawnByPlayerID")]
    public int? DrawnByPlayerId { get; init; }

    /// <summary>
    /// Whether or not the penalty is a bench penalty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsBenchPenalty")]
    public bool? IsBenchPenalty { get; init; }

    /// <summary>
    /// The PlayerID of the player who served the bench penalty
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BenchPenaltyServedByPlayerID")]
    public int? BenchPenaltyServedByPlayerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
