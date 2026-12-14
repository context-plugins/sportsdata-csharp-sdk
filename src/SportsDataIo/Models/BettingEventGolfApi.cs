using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BettingEventGolfApi
{
    /// <summary>
    /// The unique ID associated with the betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventID")]
    public int? BettingEventId { get; init; }

    /// <summary>
    /// The name of this betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The PGA season of this betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The ID associated with the type of betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventTypeID")]
    public int? BettingEventTypeId { get; init; }

    /// <summary>
    /// Indicates the type of betting event. Note: golf does not have the concept of a future type betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingEventType")]
    public string? BettingEventType { get; init; }

    /// <summary>
    /// The last day for betting on this event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public string? StartDate { get; init; }

    /// <summary>
    /// The timestamp of when this betting event was created
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The last updated date of this betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The unique ID of the tournament tied to this event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentId")]
    public int? TournamentId { get; init; }

    /// <summary>
    /// A list of the possible betting markets within a betting event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BettingMarkets")]
    public IReadOnlyList<BettingMarketGolfApi>? BettingMarkets { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BettingEventGolfApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BettingEventId.ValueEquals(other.BettingEventId)
            && Name.ValueEquals(other.Name)
            && Season.ValueEquals(other.Season)
            && BettingEventTypeId.ValueEquals(other.BettingEventTypeId)
            && BettingEventType.ValueEquals(other.BettingEventType)
            && StartDate.ValueEquals(other.StartDate)
            && Created.ValueEquals(other.Created)
            && Updated.ValueEquals(other.Updated)
            && TournamentId.ValueEquals(other.TournamentId)
            && BettingMarkets.ValueEquals(other.BettingMarkets)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BettingEventId);
        hash.AddValue(Name);
        hash.AddValue(Season);
        hash.AddValue(BettingEventTypeId);
        hash.AddValue(BettingEventType);
        hash.AddValue(StartDate);
        hash.AddValue(Created);
        hash.AddValue(Updated);
        hash.AddValue(TournamentId);
        hash.AddValue(BettingMarkets);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
