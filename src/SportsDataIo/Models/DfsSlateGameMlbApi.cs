using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlateGameMlbApi
{
    /// <summary>
    /// The SlateGameID that this SlatePlayer refers to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateGameID")]
    public int? SlateGameId { get; init; }

    /// <summary>
    /// The SlateID that this SlateGame refers to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateID")]
    public int? SlateId { get; init; }

    /// <summary>
    /// The unique ID of the game tied to this SlateGame
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The details of the Game that this SlateGame refers to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Game")]
    public GameDfsSlateGameMlbApi? Game { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
