using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlateTournament
{
    /// <summary>
    /// The unique ID of a SlateTournament (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateTournamentID")]
    public int? SlateTournamentId { get; init; }

    /// <summary>
    /// Unique ID of a Slate (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateID")]
    public int? SlateId { get; init; }

    /// <summary>
    /// The unique ID that this SlateTournament refers to. Note: This points to data in the respective sports' schedule/game/box score feeds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentID")]
    public int? TournamentId { get; init; }

    /// <summary>
    /// The details of the Tournament that this SlateTournament refers to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tournament")]
    public TournamentDfsSlateTournament? Tournament { get; init; }

    /// <summary>
    /// The unique ID of the SlateTournament as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorTournamentID")]
    public int? OperatorTournamentId { get; init; }

    /// <summary>
    /// Indicates whether this tournament was removed/deleted by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovedByOperator")]
    public bool? RemovedByOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
