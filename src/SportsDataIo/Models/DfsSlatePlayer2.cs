using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlatePlayer2
{
    /// <summary>
    /// Unique ID of a SlatePlayer (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlatePlayerID")]
    public int? SlatePlayerId { get; init; }

    /// <summary>
    /// Unique ID of a Slate (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateID")]
    public int? SlateId { get; init; }

    /// <summary>
    /// The unique ID of a SlateTournament (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateTournamentID")]
    public int? SlateTournamentId { get; init; }

    /// <summary>
    /// The unique SportsDataIO ID of the golfer that this slate refers to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The unique ID for the player tournament projection that this SlatePlayer refers to. Note: This points to data in the respective sports' projected player game stats feeds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerTournamentProjectionID")]
    public int? PlayerTournamentProjectionId { get; init; }

    /// <summary>
    /// The unique ID of the golfer as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPlayerID")]
    public string? OperatorPlayerId { get; init; }

    /// <summary>
    /// The unique ID of the SlatePlayer as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorSlatePlayerID")]
    public string? OperatorSlatePlayerId { get; init; }

    /// <summary>
    /// The golfer's name as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPlayerName")]
    public string? OperatorPlayerName { get; init; }

    /// <summary>
    /// The golfer's eligible positions for the contest as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorPosition")]
    public string? OperatorPosition { get; init; }

    /// <summary>
    /// The golfer's salary for the contest as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorSalary")]
    public int? OperatorSalary { get; init; }

    /// <summary>
    /// The golfer's eligible positions for the contest as assigned by the operator; This would include UTIL, etc. plays for those that are eligible
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorRosterSlots")]
    public IReadOnlyList<string?>? OperatorRosterSlots { get; init; }

    /// <summary>
    /// Indicates whether this player was removed/deleted by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovedByOperator")]
    public bool? RemovedByOperator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
