using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The current active season for this competition/league
/// </summary>
public record SeasonCompetitionDetail
{
    /// <summary>
    /// The unique ID of the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonId")]
    public int? SeasonId { get; init; }

    /// <summary>
    /// The unique ID of the competition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompetitionId")]
    public int? CompetitionId { get; init; }

    /// <summary>
    /// The soccer regular season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The display name of the season (e.g. 2017/2018; 2018/19; etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The display name of the competition associated with this season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompetitionName")]
    public string? CompetitionName { get; init; }

    /// <summary>
    /// The start date of the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public string? StartDate { get; init; }

    /// <summary>
    /// The end date of the season (UTC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public string? EndDate { get; init; }

    /// <summary>
    /// Indicates whether or not this season is the current season of the competition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentSeason")]
    public bool? CurrentSeason { get; init; }

    /// <summary>
    /// The unique ID of the round that this season is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rounds")]
    public IReadOnlyList<Round>? Rounds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SeasonCompetitionDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SeasonId.ValueEquals(other.SeasonId)
            && CompetitionId.ValueEquals(other.CompetitionId)
            && Season.ValueEquals(other.Season)
            && Name.ValueEquals(other.Name)
            && CompetitionName.ValueEquals(other.CompetitionName)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && CurrentSeason.ValueEquals(other.CurrentSeason)
            && Rounds.ValueEquals(other.Rounds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SeasonId);
        hash.AddValue(CompetitionId);
        hash.AddValue(Season);
        hash.AddValue(Name);
        hash.AddValue(CompetitionName);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(CurrentSeason);
        hash.AddValue(Rounds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
