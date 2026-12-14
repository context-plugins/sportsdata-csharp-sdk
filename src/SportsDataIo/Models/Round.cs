using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Round
{
    /// <summary>
    /// The unique ID of the round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoundId")]
    public int? RoundId { get; init; }

    /// <summary>
    /// The unique ID of the season this round is associated with
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonId")]
    public int? SeasonId { get; init; }

    /// <summary>
    /// The soccer regular season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season, 2=Preseason, 3=Postseason, 4=Offseason, 5=AllStar).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The display name of the round (examples: Regular Season, Semi-finals, Final, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The type of this round. Possible values: Cup; Table
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The start date of the round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public string? StartDate { get; init; }

    /// <summary>
    /// The end date of the round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public string? EndDate { get; init; }

    /// <summary>
    /// The current week that this round is in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentWeek")]
    public int? CurrentWeek { get; init; }

    /// <summary>
    /// Indicates whether or not this round is the current round of the competition/season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentRound")]
    public bool? CurrentRound { get; init; }

    /// <summary>
    /// The games and their details that are apart of this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Games")]
    public IReadOnlyList<GameSoccerApi>? Games { get; init; }

    /// <summary>
    /// The standings details associated with this round of the competition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Standings")]
    public IReadOnlyList<StandingSoccerApi>? Standings { get; init; }

    /// <summary>
    /// The team stat records associated with this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamSeasons")]
    public IReadOnlyList<TeamSeasonSoccerApi>? TeamSeasons { get; init; }

    /// <summary>
    /// Player Season stat records associated with this round
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerSeasons")]
    public IReadOnlyList<PlayerSeasonSoccerApi>? PlayerSeasons { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Round? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoundId.ValueEquals(other.RoundId)
            && SeasonId.ValueEquals(other.SeasonId)
            && Season.ValueEquals(other.Season)
            && SeasonType.ValueEquals(other.SeasonType)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && CurrentWeek.ValueEquals(other.CurrentWeek)
            && CurrentRound.ValueEquals(other.CurrentRound)
            && Games.ValueEquals(other.Games)
            && Standings.ValueEquals(other.Standings)
            && TeamSeasons.ValueEquals(other.TeamSeasons)
            && PlayerSeasons.ValueEquals(other.PlayerSeasons)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoundId);
        hash.AddValue(SeasonId);
        hash.AddValue(Season);
        hash.AddValue(SeasonType);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(CurrentWeek);
        hash.AddValue(CurrentRound);
        hash.AddValue(Games);
        hash.AddValue(Standings);
        hash.AddValue(TeamSeasons);
        hash.AddValue(PlayerSeasons);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
