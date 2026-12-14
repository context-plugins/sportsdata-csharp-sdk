using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record SeasonCwbbApi
{
    /// <summary>
    /// The college basketball season of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentSeason")]
    public int? CurrentSeason { get; init; }

    /// <summary>
    /// The year in which the season started
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartYear")]
    public int? StartYear { get; init; }

    /// <summary>
    /// The year in which the season ended
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndYear")]
    public int? EndYear { get; init; }

    /// <summary>
    /// The description of this season for display purposes (e.g. 2017-18, 2018-19, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The start date of the regular season
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegularSeasonStartDate")]
    public string? RegularSeasonStartDate { get; init; }

    /// <summary>
    /// The start date of the postseason
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostSeasonStartDate")]
    public string? PostSeasonStartDate { get; init; }

    /// <summary>
    /// The string to pass into subsequent API calls in the season parameter (e.g. 2025REG, 2025POST, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiSeason")]
    public string? ApiSeason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
