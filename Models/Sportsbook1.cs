using System.Text.Json.Serialization;
using SportsData.Core.Models;

namespace SportsData.Models;

/// <summary>
/// The name of the sportsbook that is offering this outcome for betting
/// </summary>
public record Sportsbook1
{
    /// <summary>
    /// The unique ID associated with this sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookID")]
    public int? SportsbookId { get; init; }

    /// <summary>
    /// The name of the sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
