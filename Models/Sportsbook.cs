using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The sportsbook offering this outcome for betting, Name of sportsbook, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting, The name of the sportsbook that is offering this outcome for betting, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting
/// </summary>
public record Sportsbook
{
    /// <summary>
    /// Unique ID of the sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookID")]
    public int? SportsbookId { get; init; }

    /// <summary>
    /// The name of the sportsbook(s)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
