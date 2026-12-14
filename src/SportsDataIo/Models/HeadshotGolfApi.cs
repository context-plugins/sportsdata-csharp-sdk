using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record HeadshotGolfApi
{
    /// <summary>
    /// The unique ID of the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerID")]
    public int? PlayerId { get; init; }

    /// <summary>
    /// The name of the golfer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The player's preferred hosted headshot URL. This returns the headshot with transparent background; if available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredHostedHeadshotUrl")]
    public string? PreferredHostedHeadshotUrl { get; init; }

    /// <summary>
    /// The last updated date of the player's preferred hosted headshot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredHostedHeadshotUpdated")]
    public string? PreferredHostedHeadshotUpdated { get; init; }

    /// <summary>
    /// The player's hosted headshot URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostedHeadshotWithBackgroundUrl")]
    public string? HostedHeadshotWithBackgroundUrl { get; init; }

    /// <summary>
    /// The timestamp of when the player's hosted headshot was last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostedHeadshotWithBackgroundUpdated")]
    public string? HostedHeadshotWithBackgroundUpdated { get; init; }

    /// <summary>
    /// The player's transparent background hosted headshot URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostedHeadshotNoBackgroundUrl")]
    public string? HostedHeadshotNoBackgroundUrl { get; init; }

    /// <summary>
    /// The timestamp of when the player's transparent background hosted headshot was last updated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostedHeadshotNoBackgroundUpdated")]
    public string? HostedHeadshotNoBackgroundUpdated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
