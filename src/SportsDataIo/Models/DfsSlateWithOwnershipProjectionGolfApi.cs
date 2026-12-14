using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record DfsSlateWithOwnershipProjectionGolfApi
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
    /// The day (in EST/EDT) that the slate begins (assigned by the operator).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorDay")]
    public string? OperatorDay { get; init; }

    /// <summary>
    /// The date/time (in EST/EDT) that the slate begins (assigned by the operator).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatorStartTime")]
    public string? OperatorStartTime { get; init; }

    /// <summary>
    /// The list of projected ownership
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlateOwnershipProjections")]
    public IReadOnlyList<DfsSlatePlayerOwnershipProjectionGolfApi>? SlateOwnershipProjections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DfsSlateWithOwnershipProjectionGolfApi? other)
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
            && SlateOwnershipProjections.ValueEquals(other.SlateOwnershipProjections)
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
        hash.AddValue(SlateOwnershipProjections);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
