using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlateSoccerApi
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
    public IReadOnlyList<DfsSlateGameSoccerApi>? DfsSlateGames { get; init; }

    /// <summary>
    /// The players that are included in this slate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DfsSlatePlayers")]
    public IReadOnlyList<DfsSlatePlayerSoccerApi>? DfsSlatePlayers { get; init; }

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

    public virtual bool Equals(DfsSlateSoccerApi? other)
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
            && NumberOfGames.ValueEquals(other.NumberOfGames)
            && IsMultiDaySlate.ValueEquals(other.IsMultiDaySlate)
            && RemovedByOperator.ValueEquals(other.RemovedByOperator)
            && OperatorGameType.ValueEquals(other.OperatorGameType)
            && DfsSlateGames.ValueEquals(other.DfsSlateGames)
            && DfsSlatePlayers.ValueEquals(other.DfsSlatePlayers)
            && SlateRosterSlots.ValueEquals(other.SlateRosterSlots)
            && SalaryCap.ValueEquals(other.SalaryCap)
            && CompetitionId.ValueEquals(other.CompetitionId)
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
        hash.AddValue(NumberOfGames);
        hash.AddValue(IsMultiDaySlate);
        hash.AddValue(RemovedByOperator);
        hash.AddValue(OperatorGameType);
        hash.AddValue(DfsSlateGames);
        hash.AddValue(DfsSlatePlayers);
        hash.AddValue(SlateRosterSlots);
        hash.AddValue(SalaryCap);
        hash.AddValue(CompetitionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
