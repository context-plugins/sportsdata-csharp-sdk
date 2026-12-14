using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamCbbApi
{
    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// A unique abbreviation of the team (e.g. OKL; TXTECH; USC; UK; etc.). Note: Due to being selected for uniqueness; these are not always matching broadcaster abbreviations. For that use case; use ShortDisplayName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public string? Key { get; init; }

    /// <summary>
    /// Whether or not this team is active. Note: Active = True &amp; Inactive = False
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    /// <summary>
    /// The name of the school as used in college sports (e.g. SMU, South Florida, Stony Brook, UCLA, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("School")]
    public string? School { get; init; }

    /// <summary>
    /// The mascot of the team (e.g. Sooners, Red Raiders, Trojans, Wildcats, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The AP Rank of the team (1-25)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApRank")]
    public int? ApRank { get; init; }

    /// <summary>
    /// The total number of wins by the team (conference &amp; non-conference)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// The total number of losses by the school
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// The total number of conference wins by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceWins")]
    public int? ConferenceWins { get; init; }

    /// <summary>
    /// The total number of conference losses by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceLosses")]
    public int? ConferenceLosses { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// The ID of the team's conference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceID")]
    public int? ConferenceId { get; init; }

    /// <summary>
    /// The name of the team's conference (e.g.  American Athletic, Big Ten, Conference USA)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Conference")]
    public string? Conference { get; init; }

    /// <summary>
    /// The url of the team logo image (png format)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamLogoUrl")]
    public string? TeamLogoUrl { get; init; }

    /// <summary>
    /// A abbreviation of the team as seen on most broadcasts Note: This field could have the same name for multiple teams. If a completely unique name is needed use [Key]
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortDisplayName")]
    public string? ShortDisplayName { get; init; }

    /// <summary>
    /// The active home stadium of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Stadium")]
    public StadiumVariantHmgfmh? Stadium { get; init; }

    /// <summary>
    /// The team's primary color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryColor")]
    public string? PrimaryColor { get; init; }

    /// <summary>
    /// The team's secondary color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryColor")]
    public string? SecondaryColor { get; init; }

    /// <summary>
    /// The team's tertiary color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TertiaryColor")]
    public string? TertiaryColor { get; init; }

    /// <summary>
    /// The team's quaternary color. (This is not licensed for public or commercial use)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuaternaryColor")]
    public string? QuaternaryColor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
