using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record SeasonWnbaApi
{
    /// <summary>
    /// The WNBA season for which these totals apply
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Year")]
    public int? Year { get; init; }

    /// <summary>
    /// The start date of the preseason
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreseasonStartDate")]
    public string? PreseasonStartDate { get; init; }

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
    /// The type of season that this record corresponds to  (1=Regular Season; 2=Preseason; 3=Postseason; 4=Offseason; 5=AllStar)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentSeasonType")]
    public string? CurrentSeasonType { get; init; }

    /// <summary>
    /// The string to pass into subsequent API calls in the season parameter (e.g. 2025REG, 2025POST, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApiSeason")]
    public string? ApiSeason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
