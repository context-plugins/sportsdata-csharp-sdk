using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlateGolfApi
{
    /// <summary>
    /// Unique ID of a Slate (assigned by SportsDataIO).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateID")]
    public int? SlateId { get; init; }

    /// <summary>
    /// The name of the operator who is running contests for this slate. Possible values: FanDuel, DraftKings, Yahoo, FantasyDraft, etc.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public string? Operator { get; init; }

    /// <summary>
    /// The unique ID of a slate as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorSlateID")]
    public int? OperatorSlateId { get; init; }

    /// <summary>
    /// The name of the slate as assigned by the operator. Possible values: Main; Express; Arcade; Late Night; etc.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorName")]
    public string? OperatorName { get; init; }

    /// <summary>
    /// The day (in EST/EDT) that the slate begins, as assigned by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorDay")]
    public string? OperatorDay { get; init; }

    /// <summary>
    /// The date/time (in EST/EDT) that the slate begins as assigned by the operator)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorStartTime")]
    public string? OperatorStartTime { get; init; }

    /// <summary>
    /// The total number of actual tournaments that this slate covers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfTournaments")]
    public int? NumberOfTournaments { get; init; }

    /// <summary>
    /// Indicates if this slate uses tournaments that take place on different days
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsMultiDaySlate")]
    public bool? IsMultiDaySlate { get; init; }

    /// <summary>
    /// Indicates whether this slate was removed/deleted by the operator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RemovedByOperator")]
    public bool? RemovedByOperator { get; init; }

    /// <summary>
    /// The game type of the slate as assigned by the operator. Note: will often be null as most operators only have one game type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorGameType")]
    public string? OperatorGameType { get; init; }

    /// <summary>
    /// The tournament(s) included in this slate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DfsSlateTournaments")]
    public IReadOnlyList<DfsSlateTournament>? DfsSlateTournaments { get; init; }

    /// <summary>
    /// The list of players that are included in this slate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DfsSlatePlayers")]
    public IReadOnlyList<DfsSlatePlayerGolfApi>? DfsSlatePlayers { get; init; }

    /// <summary>
    /// The positions that need to be filled for this particular slate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateRosterSlots")]
    public IReadOnlyList<string?>? SlateRosterSlots { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DfsSlateGolfApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SlateId.ValueEquals(other.SlateId)
            && Operator.ValueEquals(other.Operator)
            && OperatorSlateId.ValueEquals(other.OperatorSlateId)
            && OperatorName.ValueEquals(other.OperatorName)
            && OperatorDay.ValueEquals(other.OperatorDay)
            && OperatorStartTime.ValueEquals(other.OperatorStartTime)
            && NumberOfTournaments.ValueEquals(other.NumberOfTournaments)
            && IsMultiDaySlate.ValueEquals(other.IsMultiDaySlate)
            && RemovedByOperator.ValueEquals(other.RemovedByOperator)
            && OperatorGameType.ValueEquals(other.OperatorGameType)
            && DfsSlateTournaments.ValueEquals(other.DfsSlateTournaments)
            && DfsSlatePlayers.ValueEquals(other.DfsSlatePlayers)
            && SlateRosterSlots.ValueEquals(other.SlateRosterSlots)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SlateId);
        hash.AddValue(Operator);
        hash.AddValue(OperatorSlateId);
        hash.AddValue(OperatorName);
        hash.AddValue(OperatorDay);
        hash.AddValue(OperatorStartTime);
        hash.AddValue(NumberOfTournaments);
        hash.AddValue(IsMultiDaySlate);
        hash.AddValue(RemovedByOperator);
        hash.AddValue(OperatorGameType);
        hash.AddValue(DfsSlateTournaments);
        hash.AddValue(DfsSlatePlayers);
        hash.AddValue(SlateRosterSlots);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
