using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// The information of the home goaltender (PlayerID, TeamID, Team, First &amp; Last Name, Jersey Number, Confirmed)
/// </summary>
public record GoaltenderStartingGoaltendersVariantHljusx
{
    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO. Note: this ID will stay with the player throughout their entire career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The unique ID of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team the goaltender belongs to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The first name of the goaltender
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The goaltender's last name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The goaltender's jersey number
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Jersey")]
    public int? Jersey { get; init; }

    /// <summary>
    /// Indicates whether the starting goaltender is projected or confirmed
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Confirmed")]
    public bool? Confirmed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
