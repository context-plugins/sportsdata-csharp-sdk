using System.Text.Json.Serialization;

namespace Sportsdata.Models;

/// <summary>
/// The sportsbook offering this outcome for betting, Name of sportsbook, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting, Name of sportsbook, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting, The sportsbook offering this outcome for betting
/// </summary>
public record Sportsbook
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
}
