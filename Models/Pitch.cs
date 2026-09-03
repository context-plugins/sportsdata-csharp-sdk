using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Pitch
{
    /// <summary>
    /// The unique ID of the pitch
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchID")]
    public int? PitchId { get; init; }

    /// <summary>
    /// The unique ID of the play assigned by SportsDataIO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayID")]
    public int? PlayId { get; init; }

    /// <summary>
    /// The number of pitches in the at bat in which the pitch occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchNumberThisAtBat")]
    public int? PitchNumberThisAtBat { get; init; }

    /// <summary>
    /// The PlayerID of the pitcher who threw the pitch
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitcherID")]
    public int? PitcherId { get; init; }

    /// <summary>
    /// The unique PlayerID of the hitter who represents the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HitterID")]
    public int? HitterId { get; init; }

    /// <summary>
    /// The number of outs when the pitch occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outs")]
    public int? Outs { get; init; }

    /// <summary>
    /// The number of balls the pitcher has thrown before the current pitch
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BallsBeforePitch")]
    public int? BallsBeforePitch { get; init; }

    /// <summary>
    /// The number of strikes the pitcher has thrown before the current pitch
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StrikesBeforePitch")]
    public int? StrikesBeforePitch { get; init; }

    /// <summary>
    /// Whether the pitch was a strike (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Strike")]
    public bool? Strike { get; init; }

    /// <summary>
    /// Whether the pitch was a ball (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ball")]
    public bool? Ball { get; init; }

    /// <summary>
    /// Whether the pitch was hit foul (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Foul")]
    public bool? Foul { get; init; }

    /// <summary>
    /// Whether the hitter struck out swinging (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Swinging")]
    public bool? Swinging { get; init; }

    /// <summary>
    /// Whether or not the hitter struck out looking (returns true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Looking")]
    public bool? Looking { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
