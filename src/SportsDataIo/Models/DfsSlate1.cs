using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlate1
{
    /// <summary>
    /// The unique ID of the slate as assigned by SportsDataIO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateID")]
    public int? SlateId { get; init; }

    /// <summary>
    /// The name of the operator who is running contests for this slate. Possible values: FanDuel; DraftKings; Yahoo; FantasyDraft; etc.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public string? Operator { get; init; }

    /// <summary>
    /// Unique ID of a slate (assigned by the operator).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorSlateID")]
    public int? OperatorSlateId { get; init; }

    /// <summary>
    /// The name of the slate (assigned by the operator). Possible values: Main, Express, Arcade, Late Night, etc.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorName")]
    public string? OperatorName { get; init; }

    /// <summary>
    /// The day (in UTC) that the slate begins (assigned by the operator).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorDay")]
    public string? OperatorDay { get; init; }

    /// <summary>
    /// The date/time (in UTC) that the slate begins (assigned by the operator).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorStartTime")]
    public string? OperatorStartTime { get; init; }

    /// <summary>
    /// The number of actual games that this slate covers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfGames")]
    public int? NumberOfGames { get; init; }

    /// <summary>
    /// Whether this slate uses games that take place on different days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMultiDaySlate")]
    public bool? IsMultiDaySlate { get; init; }

    /// <summary>
    /// Indicates whether this slate was removed/deleted by the operator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovedByOperator")]
    public bool? RemovedByOperator { get; init; }

    /// <summary>
    /// The game type of the slate. Will often be null as most operators only have one game type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorGameType")]
    public string? OperatorGameType { get; init; }

    /// <summary>
    /// The games that are included in this slate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DfsSlateGames")]
    public IReadOnlyList<DfsSlateGame1>? DfsSlateGames { get; init; }

    /// <summary>
    /// The players that are included in this slate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DfsSlatePlayers")]
    public IReadOnlyList<DfsSlatePlayer1>? DfsSlatePlayers { get; init; }

    /// <summary>
    /// The positions that need to be filled for this particular slate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateRosterSlots")]
    public IReadOnlyList<string?>? SlateRosterSlots { get; init; }

    /// <summary>
    /// The salary cap for the current slate (is null for slates with no salary cap such a Tiers gametypes)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalaryCap")]
    public int? SalaryCap { get; init; }

    /// <summary>
    /// The Id of the competition related to this slate (Premier League, Champions League, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompetitionId")]
    public int? CompetitionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
