using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record TeamLine
{
    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// "The abbreviation [Key] of the team associated with this market (Ex. BOS, EDM, LAK)"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Key")]
    public string? Key { get; init; }

    /// <summary>
    /// The team's full name (ex. Minnesota Wild; New York Islanders)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullName")]
    public string? FullName { get; init; }

    /// <summary>
    /// The even strength lines for this team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvenStrengthLines")]
    public IReadOnlyList<PlayerLine>? EvenStrengthLines { get; init; }

    /// <summary>
    /// The power play lines for a given team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerPlayLines")]
    public IReadOnlyList<PlayerLine>? PowerPlayLines { get; init; }

    /// <summary>
    /// The short-handed/penalty-kill lines for this team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortHandedLines")]
    public IReadOnlyList<PlayerLine>? ShortHandedLines { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
