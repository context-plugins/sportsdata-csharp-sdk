using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Tournament
{
    /// <summary>
    /// The unique ID of the tournament. Note: this field is specific to March Madness tournament &amp; does not include other tournaments
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentID")]
    public int? TournamentId { get; init; }

    /// <summary>
    /// The season that the tournament occurs in. Note: season is a single year that the majority of the season occurs in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The name of the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Where the tournament in question is located/being played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// Shows a list of games that are held within a tournament for a given season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Games")]
    public IReadOnlyList<GameCbbApi>? Games { get; init; }

    /// <summary>
    /// The region that is designated to be in the top-left of the NCAA Tournament bracket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeftTopBracketConference")]
    public string? LeftTopBracketConference { get; init; }

    /// <summary>
    /// The region that is designated to be in the bottom-left of the NCAA Tournament bracket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LeftBottomBracketConference")]
    public string? LeftBottomBracketConference { get; init; }

    /// <summary>
    /// The region that is designated to be in the top-right of the NCAA Tournament bracket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RightTopBracketConference")]
    public string? RightTopBracketConference { get; init; }

    /// <summary>
    /// The region that is designated to be in the bottom-right of the NCAA Tournament bracket
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RightBottomBracketConference")]
    public string? RightBottomBracketConference { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Tournament? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TournamentId.ValueEquals(other.TournamentId)
            && Season.ValueEquals(other.Season)
            && Name.ValueEquals(other.Name)
            && Location.ValueEquals(other.Location)
            && Games.ValueEquals(other.Games)
            && LeftTopBracketConference.ValueEquals(other.LeftTopBracketConference)
            && LeftBottomBracketConference.ValueEquals(other.LeftBottomBracketConference)
            && RightTopBracketConference.ValueEquals(other.RightTopBracketConference)
            && RightBottomBracketConference.ValueEquals(other.RightBottomBracketConference)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TournamentId);
        hash.AddValue(Season);
        hash.AddValue(Name);
        hash.AddValue(Location);
        hash.AddValue(Games);
        hash.AddValue(LeftTopBracketConference);
        hash.AddValue(LeftBottomBracketConference);
        hash.AddValue(RightTopBracketConference);
        hash.AddValue(RightBottomBracketConference);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
