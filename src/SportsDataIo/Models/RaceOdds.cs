using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record RaceOdds
{
    /// <summary>
    /// The unique ID of this race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RaceID")]
    public int? RaceId { get; init; }

    /// <summary>
    /// The unique ID of the series that this race is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeriesID")]
    public int? SeriesId { get; init; }

    /// <summary>
    /// The name of the series that this race is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeriesName")]
    public string? SeriesName { get; init; }

    /// <summary>
    /// The season that this race is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The name of this race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The day of this race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Day")]
    public string? Day { get; init; }

    /// <summary>
    /// The date/time of this race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateTime")]
    public string? DateTime { get; init; }

    /// <summary>
    /// The name of the track for this race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Track")]
    public string? Track { get; init; }

    /// <summary>
    /// Indicates whether this race is currently in progress
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsInProgress")]
    public bool? IsInProgress { get; init; }

    /// <summary>
    /// Indicates whether this race is over
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsOver")]
    public bool? IsOver { get; init; }

    /// <summary>
    /// List of the odds leading up to the start of the race
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreGameOdds")]
    public IReadOnlyList<DriverRaceOdd>? PreGameOdds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RaceOdds? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RaceId.ValueEquals(other.RaceId)
            && SeriesId.ValueEquals(other.SeriesId)
            && SeriesName.ValueEquals(other.SeriesName)
            && Season.ValueEquals(other.Season)
            && Name.ValueEquals(other.Name)
            && Day.ValueEquals(other.Day)
            && DateTime.ValueEquals(other.DateTime)
            && Track.ValueEquals(other.Track)
            && IsInProgress.ValueEquals(other.IsInProgress)
            && IsOver.ValueEquals(other.IsOver)
            && PreGameOdds.ValueEquals(other.PreGameOdds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RaceId);
        hash.AddValue(SeriesId);
        hash.AddValue(SeriesName);
        hash.AddValue(Season);
        hash.AddValue(Name);
        hash.AddValue(Day);
        hash.AddValue(DateTime);
        hash.AddValue(Track);
        hash.AddValue(IsInProgress);
        hash.AddValue(IsOver);
        hash.AddValue(PreGameOdds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
