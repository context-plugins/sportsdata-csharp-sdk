using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

/// <summary>
/// Home team starting pitcher. Note: this is a probable pitcher until confirmed field = TRUE.
/// </summary>
public record LineupStartingLineupsVariantTibzho
{
    /// <summary>
    /// The player's unique PlayerID as assigned by SportsDataIO Note: this ID will stay with the player throughout their MLB career
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The team's unique TeamID as assigned by SportsDataIO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamID")]
    public int? TeamId { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The player's first name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The player's last name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// Where the player batted in the lineup for the game (1;2;3; etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BattingOrder")]
    public int? BattingOrder { get; init; }

    /// <summary>
    /// Player's position in the starting lineup (if started); otherwise the position he substituted for
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Position")]
    public string? Position { get; init; }

    /// <summary>
    /// Indicates if this player is starting. Note: started = 1 and non starting= 0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Starting")]
    public bool? Starting { get; init; }

    /// <summary>
    /// Indicates if batting order has been confirmed (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Confirmed")]
    public bool? Confirmed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
