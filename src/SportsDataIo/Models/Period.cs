using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Period
{
    /// <summary>
    /// The unique ID associated of this period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PeriodID")]
    public int? PeriodId { get; init; }

    /// <summary>
    /// The unique ID of this game tied to this period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GameID")]
    public int? GameId { get; init; }

    /// <summary>
    /// The name of the period (possible values: 1; 2; 3; SO; OT; OT2; OT3; OT4; etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Total goals scored by the away team in a given period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayScore")]
    public int? AwayScore { get; init; }

    /// <summary>
    /// Total goals scored by the home team in the period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeScore")]
    public int? HomeScore { get; init; }

    /// <summary>
    /// The details of the scoring plays that occurred during this period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringPlays")]
    public IReadOnlyList<ScoringPlayNhlApi>? ScoringPlays { get; init; }

    /// <summary>
    /// The details of the penalties that occurred during this period
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Penalties")]
    public IReadOnlyList<Penalty>? Penalties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Period? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PeriodId.ValueEquals(other.PeriodId)
            && GameId.ValueEquals(other.GameId)
            && Name.ValueEquals(other.Name)
            && AwayScore.ValueEquals(other.AwayScore)
            && HomeScore.ValueEquals(other.HomeScore)
            && ScoringPlays.ValueEquals(other.ScoringPlays)
            && Penalties.ValueEquals(other.Penalties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PeriodId);
        hash.AddValue(GameId);
        hash.AddValue(Name);
        hash.AddValue(AwayScore);
        hash.AddValue(HomeScore);
        hash.AddValue(ScoringPlays);
        hash.AddValue(Penalties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
