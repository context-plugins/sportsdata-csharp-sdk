using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record CompetitionDetail
{
    /// <summary>
    /// The current active season for this competition/league
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentSeason")]
    public SeasonCompetitionDetail? CurrentSeason { get; init; }

    /// <summary>
    /// The list of active teams associated with this competition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Teams")]
    public IReadOnlyList<TeamDetail>? Teams { get; init; }

    /// <summary>
    /// The complete schedule for the current season of this competition/league
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Games")]
    public IReadOnlyList<GameSoccerApi>? Games { get; init; }

    /// <summary>
    /// The unique ID of the competition/league
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompetitionId")]
    public int? CompetitionId { get; init; }

    /// <summary>
    /// The unique ID of the area where this competition/league is played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AreaId")]
    public int? AreaId { get; init; }

    /// <summary>
    /// The display name of the area where this competition/league is played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AreaName")]
    public string? AreaName { get; init; }

    /// <summary>
    /// The display name of the competition/league
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The gender of the players on the team Possible Values: Male; Female
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gender")]
    public string? Gender { get; init; }

    /// <summary>
    /// The type of this competition/league Possible values: Club; International
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The format of the competition/league.  Possible values: Domestic League; International Cup
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Format")]
    public string? Format { get; init; }

    /// <summary>
    /// The seasons associated with this competition/league
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Seasons")]
    public IReadOnlyList<SeasonSoccerApi>? Seasons { get; init; }

    /// <summary>
    /// The unique string key of the competition/league
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public string? Key { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CompetitionDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrentSeason.ValueEquals(other.CurrentSeason)
            && Teams.ValueEquals(other.Teams)
            && Games.ValueEquals(other.Games)
            && CompetitionId.ValueEquals(other.CompetitionId)
            && AreaId.ValueEquals(other.AreaId)
            && AreaName.ValueEquals(other.AreaName)
            && Name.ValueEquals(other.Name)
            && Gender.ValueEquals(other.Gender)
            && Type.ValueEquals(other.Type)
            && Format.ValueEquals(other.Format)
            && Seasons.ValueEquals(other.Seasons)
            && Key.ValueEquals(other.Key)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrentSeason);
        hash.AddValue(Teams);
        hash.AddValue(Games);
        hash.AddValue(CompetitionId);
        hash.AddValue(AreaId);
        hash.AddValue(AreaName);
        hash.AddValue(Name);
        hash.AddValue(Gender);
        hash.AddValue(Type);
        hash.AddValue(Format);
        hash.AddValue(Seasons);
        hash.AddValue(Key);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
