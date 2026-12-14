using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record SeasonCbbApi
{
    /// <summary>
    /// The season that the game occurs in. Note: season is a single year that the majority of the season occurs in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Season")]
    public int? Season { get; init; }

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
    /// The description of this season for display purposes (e.g. 2024-25; 2025-26; etc)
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
