using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The details of the Tournament that this SlateTournament refers to.
/// </summary>
public record TournamentDfsSlateTournament
{
    /// <summary>
    /// The unique ID of the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TournamentID")]
    public int? TournamentId { get; init; }

    /// <summary>
    /// The name of the tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The start date of this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDate")]
    public string? StartDate { get; init; }

    /// <summary>
    /// The end date of this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public string? EndDate { get; init; }

    /// <summary>
    /// Indicates whether this tournament is over
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsOver")]
    public bool? IsOver { get; init; }

    /// <summary>
    /// Indicates whether this tournament is in progress
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsInProgress")]
    public bool? IsInProgress { get; init; }

    /// <summary>
    /// The name of the venue where this tournament takes place
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Venue")]
    public string? Venue { get; init; }

    /// <summary>
    /// The location where this tournament is played
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Location")]
    public string? Location { get; init; }

    /// <summary>
    /// The 18-hole par of this course
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Par")]
    public int? Par { get; init; }

    /// <summary>
    /// The total course yardage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Yards")]
    public int? Yards { get; init; }

    /// <summary>
    /// The total prize money of this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Purse")]
    public double? Purse { get; init; }

    /// <summary>
    /// The first tee time of the upcoming round of this tournament (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartDateTime")]
    public string? StartDateTime { get; init; }

    /// <summary>
    /// Indicates whether this tournament is canceled or not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Canceled")]
    public bool? Canceled { get; init; }

    /// <summary>
    /// Indicates whether this tournament is covered. Note: only stroke format tournaments are covered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Covered")]
    public bool? Covered { get; init; }

    /// <summary>
    /// The city where this course is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The state where this course is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    /// <summary>
    /// The zip code where this course is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZipCode")]
    public string? ZipCode { get; init; }

    /// <summary>
    /// The country where this course is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Country")]
    public string? Country { get; init; }

    /// <summary>
    /// The description of the time zone in which the course is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeZone")]
    public string? TimeZone { get; init; }

    /// <summary>
    /// The format of the tournament (possible values: Stroke, Match, Team, Stableford)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Format")]
    public string? Format { get; init; }

    /// <summary>
    /// The details of the rounds of this tournament
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rounds")]
    public IReadOnlyList<RoundGolfApi>? Rounds { get; init; }

    /// <summary>
    /// The unique ID of this tournament in the SportRadar API
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportRadarTournamentID")]
    public string? SportRadarTournamentId { get; init; }

    /// <summary>
    /// Shows the type of odds coverage for the tournament, with possible values being 'None'; 'Limited'; or 'Full'
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OddsCoverage")]
    public string? OddsCoverage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TournamentDfsSlateTournament? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TournamentId.ValueEquals(other.TournamentId)
            && Name.ValueEquals(other.Name)
            && StartDate.ValueEquals(other.StartDate)
            && EndDate.ValueEquals(other.EndDate)
            && IsOver.ValueEquals(other.IsOver)
            && IsInProgress.ValueEquals(other.IsInProgress)
            && Venue.ValueEquals(other.Venue)
            && Location.ValueEquals(other.Location)
            && Par.ValueEquals(other.Par)
            && Yards.ValueEquals(other.Yards)
            && Purse.ValueEquals(other.Purse)
            && StartDateTime.ValueEquals(other.StartDateTime)
            && Canceled.ValueEquals(other.Canceled)
            && Covered.ValueEquals(other.Covered)
            && City.ValueEquals(other.City)
            && State.ValueEquals(other.State)
            && ZipCode.ValueEquals(other.ZipCode)
            && Country.ValueEquals(other.Country)
            && TimeZone.ValueEquals(other.TimeZone)
            && Format.ValueEquals(other.Format)
            && Rounds.ValueEquals(other.Rounds)
            && SportRadarTournamentId.ValueEquals(other.SportRadarTournamentId)
            && OddsCoverage.ValueEquals(other.OddsCoverage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TournamentId);
        hash.AddValue(Name);
        hash.AddValue(StartDate);
        hash.AddValue(EndDate);
        hash.AddValue(IsOver);
        hash.AddValue(IsInProgress);
        hash.AddValue(Venue);
        hash.AddValue(Location);
        hash.AddValue(Par);
        hash.AddValue(Yards);
        hash.AddValue(Purse);
        hash.AddValue(StartDateTime);
        hash.AddValue(Canceled);
        hash.AddValue(Covered);
        hash.AddValue(City);
        hash.AddValue(State);
        hash.AddValue(ZipCode);
        hash.AddValue(Country);
        hash.AddValue(TimeZone);
        hash.AddValue(Format);
        hash.AddValue(Rounds);
        hash.AddValue(SportRadarTournamentId);
        hash.AddValue(OddsCoverage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
