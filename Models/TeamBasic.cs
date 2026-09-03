using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamBasic
{
    /// <summary>
    /// Abbreviation [Key] of the team (e.g. LAC; PHI; NE; IND; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public string? Key { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The auto-generated unique ID of the Team, that avoids collisions with PlayerIDs.  This is useful when combining players and fantasy defenses to create fantasy teams.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The city/location of the team (e.g. Minnesota; Philadelphia; New England; Indianapolis; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The mascot of the team (e.g. Chargers, Eagles, Patriots, Colts, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The conference of the team (e.g. AFC or NFC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Conference")]
    public string? Conference { get; init; }

    /// <summary>
    /// The division of the team (e.g. East, North, South, West)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Division")]
    public string? Division { get; init; }

    /// <summary>
    /// The full name of the team (e.g. New England Patriots)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullName")]
    public string? FullName { get; init; }

    /// <summary>
    /// The unique ID of the team's current home stadium
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StadiumID")]
    public int? StadiumId { get; init; }

    /// <summary>
    /// The bye week of the team in the upcoming or current regular season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ByeWeek")]
    public int? ByeWeek { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The current head coach of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HeadCoach")]
    public string? HeadCoach { get; init; }

    /// <summary>
    /// The team's first color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryColor")]
    public string? PrimaryColor { get; init; }

    /// <summary>
    /// The team's second color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryColor")]
    public string? SecondaryColor { get; init; }

    /// <summary>
    /// The team's third color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TertiaryColor")]
    public string? TertiaryColor { get; init; }

    /// <summary>
    /// The team's fourth color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuaternaryColor")]
    public string? QuaternaryColor { get; init; }

    /// <summary>
    /// The link to the team's logo hosted on Wikipedia (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WikipediaLogoURL")]
    public string? WikipediaLogoUrl { get; init; }

    /// <summary>
    /// The link to the team's wordmark logo hosted on Wikipedia (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WikipediaWordMarkURL")]
    public string? WikipediaWordMarkUrl { get; init; }

    /// <summary>
    /// The current offensive coordinator of the team. Note: field will be NULL if team doesn't have an OFF coordinator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveCoordinator")]
    public string? OffensiveCoordinator { get; init; }

    /// <summary>
    /// The current defensive coordinator of the team. Note: field will be NULL if team doesn't have an DEFF coordinator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveCoordinator")]
    public string? DefensiveCoordinator { get; init; }

    /// <summary>
    /// The current special teams coordinator of the team. Note: field will be NULL if team doesn't have an ST coordinator
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpecialTeamsCoach")]
    public string? SpecialTeamsCoach { get; init; }

    /// <summary>
    /// The offensive scheme this team runs (PRO, 2TE, 3WR).  This is decided at our discretion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OffensiveScheme")]
    public string? OffensiveScheme { get; init; }

    /// <summary>
    /// The current defensive scheme this team runs (3-4, 4-3)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefensiveScheme")]
    public string? DefensiveScheme { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
