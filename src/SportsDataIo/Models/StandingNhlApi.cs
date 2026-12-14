using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record StandingNhlApi
{
    /// <summary>
    /// The NHL regular season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

    /// <summary>
    /// The type of season that this record corresponds to (1=Regular Season; 2=Preseason; 3=Postseason; 5=AllStar; 6=Exhibition).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeasonType")]
    public int? SeasonType { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team associated with this market (Ex. BOS, EDM, LAK)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public string? Key { get; init; }

    /// <summary>
    /// The city/location of the team (e.g. Los Angeles; Philadelphia; Boston; Chicago; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The team's full name (ex. Minnesota Wild; New York Islanders)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The conference of the team (possible values: Eastern; Western)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Conference")]
    public string? Conference { get; init; }

    /// <summary>
    /// The division of the team (e.g. Atlantic; Metropolitan; Central; or Pacific)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Division")]
    public string? Division { get; init; }

    /// <summary>
    /// Total number of wins by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Wins")]
    public int? Wins { get; init; }

    /// <summary>
    /// Total losses for a team in the regular season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Losses")]
    public int? Losses { get; init; }

    /// <summary>
    /// Total overtime losses by the team in the season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OvertimeLosses")]
    public int? OvertimeLosses { get; init; }

    /// <summary>
    /// The team's winning percentage
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Percentage")]
    public double? Percentage { get; init; }

    /// <summary>
    /// Total number of conference wins for a team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceWins")]
    public int? ConferenceWins { get; init; }

    /// <summary>
    /// Total number of conference losses for a team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceLosses")]
    public int? ConferenceLosses { get; init; }

    /// <summary>
    /// Total number of division wins by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionWins")]
    public int? DivisionWins { get; init; }

    /// <summary>
    /// Total number of division losses by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionLosses")]
    public int? DivisionLosses { get; init; }

    /// <summary>
    /// Total regular season shutout wins by the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShutoutWins")]
    public int? ShutoutWins { get; init; }

    /// <summary>
    /// Team rank at the conference level
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceRank")]
    public int? ConferenceRank { get; init; }

    /// <summary>
    /// Team rank at the division level
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionRank")]
    public int? DivisionRank { get; init; }

    /// <summary>
    /// A globally unique ID for this team. This value is guaranteed to be unique across all sports/leagues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalTeamID")]
    public int? GlobalTeamId { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched their division; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedDivision")]
    public bool? ClinchedDivision { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched a playoff spot; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedPlayoffBerth")]
    public bool? ClinchedPlayoffBerth { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched the best record in their respective conference; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedBestRecordInConference")]
    public bool? ClinchedBestRecordInConference { get; init; }

    /// <summary>
    /// Returns TRUE if team has clinched best record in NHL (President's Trophy); FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClinchedPresidentsTrophy")]
    public bool? ClinchedPresidentsTrophy { get; init; }

    /// <summary>
    /// Returns TRUE if team has been eliminated from playoff contention; FALSE if not
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EliminatedFromPlayoffContention")]
    public bool? EliminatedFromPlayoffContention { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
