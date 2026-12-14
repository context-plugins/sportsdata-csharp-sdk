using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TournamentRound
{
    /// <summary>
    /// The unique ID of the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentID")]
    public int? TournamentId { get; init; }

    /// <summary>
    /// The unique ID of this player/tournament combination
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerTournamentID")]
    public int? PlayerTournamentId { get; init; }

    /// <summary>
    /// The total score of the golfer for this tournament as compared to par
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalScore")]
    public double? TotalScore { get; init; }

    /// <summary>
    /// The total strokes this golfer has for this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalStrokes")]
    public double? TotalStrokes { get; init; }

    /// <summary>
    /// PlayerRoundScore object
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerRoundScore")]
    public IReadOnlyList<PlayerRoundScore>? PlayerRoundScore { get; init; }

    /// <summary>
    /// The unique ID of the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The first name of the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The last name of this golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The golfer's weight (in pounds)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Weight")]
    public int? Weight { get; init; }

    /// <summary>
    /// Indicates whether this golfer swings right-handed (R) or left-handed (L)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Swings")]
    public string? Swings { get; init; }

    /// <summary>
    /// The year that this golfer made his PGA debut
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PgaDebut")]
    public int? PgaDebut { get; init; }

    /// <summary>
    /// The country where this golfer is from
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// The golfer's date of birth
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthDate")]
    public string? BirthDate { get; init; }

    /// <summary>
    /// The city where this golfer was born
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthCity")]
    public string? BirthCity { get; init; }

    /// <summary>
    /// The state where this golfer was born. Note: This field is null for any golfer born outside the US, Canada, and Australia
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BirthState")]
    public string? BirthState { get; init; }

    /// <summary>
    /// The college that this golfer attended
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("College")]
    public string? College { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TournamentRound? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TournamentId.ValueEquals(other.TournamentId)
            && PlayerTournamentId.ValueEquals(other.PlayerTournamentId)
            && TotalScore.ValueEquals(other.TotalScore)
            && TotalStrokes.ValueEquals(other.TotalStrokes)
            && PlayerRoundScore.ValueEquals(other.PlayerRoundScore)
            && PlayerId.ValueEquals(other.PlayerId)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && Weight.ValueEquals(other.Weight)
            && Swings.ValueEquals(other.Swings)
            && PgaDebut.ValueEquals(other.PgaDebut)
            && Country.ValueEquals(other.Country)
            && BirthDate.ValueEquals(other.BirthDate)
            && BirthCity.ValueEquals(other.BirthCity)
            && BirthState.ValueEquals(other.BirthState)
            && College.ValueEquals(other.College)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TournamentId);
        hash.AddValue(PlayerTournamentId);
        hash.AddValue(TotalScore);
        hash.AddValue(TotalStrokes);
        hash.AddValue(PlayerRoundScore);
        hash.AddValue(PlayerId);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(Weight);
        hash.AddValue(Swings);
        hash.AddValue(PgaDebut);
        hash.AddValue(Country);
        hash.AddValue(BirthDate);
        hash.AddValue(BirthCity);
        hash.AddValue(BirthState);
        hash.AddValue(College);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
