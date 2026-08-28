using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

public record Series1
{
    /// <summary>
    /// The unique ID of this series
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeriesID")]
    public int? SeriesId { get; init; }

    /// <summary>
    /// The name of this series
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
