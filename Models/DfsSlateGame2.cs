using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record DfsSlateGame2
{
    /// <summary>
    /// Unique ID of a SlateGame (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateGameID")]
    public int? SlateGameId { get; init; }

    /// <summary>
    /// Unique ID of a Slate (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateID")]
    public int? SlateId { get; init; }

    /// <summary>
    /// The unique ID of this game tied to this SlateGame
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// Unique ID of a SlateGame (assigned by the operator)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorGameID")]
    public int? OperatorGameId { get; init; }

    /// <summary>
    /// Indicates whether this game was removed/deleted by the operator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovedByOperator")]
    public bool? RemovedByOperator { get; init; }

    /// <summary>
    /// Unique ID of the Score/Game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreID")]
    public int? ScoreId { get; init; }

    /// <summary>
    /// The details of the Score/Game that this SlateGame refers to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public Schedule1? Game { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
