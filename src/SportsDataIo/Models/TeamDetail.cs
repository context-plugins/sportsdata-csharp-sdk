using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamDetail
{
    /// <summary>
    /// The players who are current on this team's active roster/squad
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Players")]
    public IReadOnlyList<PlayerSoccerApi>? Players { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamId")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The unique ID of the team's current home arena
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AreaId")]
    public int? AreaId { get; init; }

    /// <summary>
    /// The unique ID of the team's venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VenueId")]
    public int? VenueId { get; init; }

    /// <summary>
    /// Abbreviation of the team (e.g. LIV; ARS; MNU; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public string? Key { get; init; }

    /// <summary>
    /// The mascot of the team (e.g. The Reds, The Gunners, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The full name of the team (e.g. Liverpool Football Club, Arsenal Football Club, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullName")]
    public string? FullName { get; init; }

    /// <summary>
    /// Whether or not this team is active (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// The area name of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AreaName")]
    public string? AreaName { get; init; }

    /// <summary>
    /// The name of the home team's venue
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VenueName")]
    public string? VenueName { get; init; }

    /// <summary>
    /// The gender of the players on the team. Possible Values: Male; Female
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gender")]
    public string? Gender { get; init; }

    /// <summary>
    /// The type of this team. Possible values: Club, National
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The address of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Address")]
    public string? Address { get; init; }

    /// <summary>
    /// The city of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The zip code of the team's home location
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Zip")]
    public string? Zip { get; init; }

    /// <summary>
    /// The phone number of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Phone")]
    public string? Phone { get; init; }

    /// <summary>
    /// The fax number of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fax")]
    public string? Fax { get; init; }

    /// <summary>
    /// The website address of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Website")]
    public string? Website { get; init; }

    /// <summary>
    /// The email of the home team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Email")]
    public string? Email { get; init; }

    /// <summary>
    /// The calendar year that the team was founded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Founded")]
    public int? Founded { get; init; }

    /// <summary>
    /// The primary color of this team's logo/uniform/branding
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClubColor1")]
    public string? ClubColor1 { get; init; }

    /// <summary>
    /// The secondary color of this team's logo/uniform/branding
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClubColor2")]
    public string? ClubColor2 { get; init; }

    /// <summary>
    /// The tertiary color of this team's logo/uniform/branding
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClubColor3")]
    public string? ClubColor3 { get; init; }

    /// <summary>
    /// A nickname for this team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nickname1")]
    public string? Nickname1 { get; init; }

    /// <summary>
    /// A nickname for this team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nickname2")]
    public string? Nickname2 { get; init; }

    /// <summary>
    /// A nickname for this team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nickname3")]
    public string? Nickname3 { get; init; }

    /// <summary>
    /// The link to the team's logo hosted on Wikipedia (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WikipediaLogoUrl")]
    public string? WikipediaLogoUrl { get; init; }

    /// <summary>
    /// The link to the team's wordmark logo hosted on Wikipedia (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WikipediaWordMarkUrl")]
    public string? WikipediaWordMarkUrl { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamId")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The official FIFA country code, for national teams only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FifaCountryCode")]
    public string? FifaCountryCode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TeamDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Players.ValueEquals(other.Players)
            && TeamId.ValueEquals(other.TeamId)
            && AreaId.ValueEquals(other.AreaId)
            && VenueId.ValueEquals(other.VenueId)
            && Key.ValueEquals(other.Key)
            && Name.ValueEquals(other.Name)
            && FullName.ValueEquals(other.FullName)
            && Active.ValueEquals(other.Active)
            && AreaName.ValueEquals(other.AreaName)
            && VenueName.ValueEquals(other.VenueName)
            && Gender.ValueEquals(other.Gender)
            && Type.ValueEquals(other.Type)
            && Address.ValueEquals(other.Address)
            && City.ValueEquals(other.City)
            && Zip.ValueEquals(other.Zip)
            && Phone.ValueEquals(other.Phone)
            && Fax.ValueEquals(other.Fax)
            && Website.ValueEquals(other.Website)
            && Email.ValueEquals(other.Email)
            && Founded.ValueEquals(other.Founded)
            && ClubColor1.ValueEquals(other.ClubColor1)
            && ClubColor2.ValueEquals(other.ClubColor2)
            && ClubColor3.ValueEquals(other.ClubColor3)
            && Nickname1.ValueEquals(other.Nickname1)
            && Nickname2.ValueEquals(other.Nickname2)
            && Nickname3.ValueEquals(other.Nickname3)
            && WikipediaLogoUrl.ValueEquals(other.WikipediaLogoUrl)
            && WikipediaWordMarkUrl.ValueEquals(other.WikipediaWordMarkUrl)
            && GlobalTeamId.ValueEquals(other.GlobalTeamId)
            && FifaCountryCode.ValueEquals(other.FifaCountryCode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Players);
        hash.AddValue(TeamId);
        hash.AddValue(AreaId);
        hash.AddValue(VenueId);
        hash.AddValue(Key);
        hash.AddValue(Name);
        hash.AddValue(FullName);
        hash.AddValue(Active);
        hash.AddValue(AreaName);
        hash.AddValue(VenueName);
        hash.AddValue(Gender);
        hash.AddValue(Type);
        hash.AddValue(Address);
        hash.AddValue(City);
        hash.AddValue(Zip);
        hash.AddValue(Phone);
        hash.AddValue(Fax);
        hash.AddValue(Website);
        hash.AddValue(Email);
        hash.AddValue(Founded);
        hash.AddValue(ClubColor1);
        hash.AddValue(ClubColor2);
        hash.AddValue(ClubColor3);
        hash.AddValue(Nickname1);
        hash.AddValue(Nickname2);
        hash.AddValue(Nickname3);
        hash.AddValue(WikipediaLogoUrl);
        hash.AddValue(WikipediaWordMarkUrl);
        hash.AddValue(GlobalTeamId);
        hash.AddValue(FifaCountryCode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
