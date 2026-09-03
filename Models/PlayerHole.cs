using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayerHole
{
    /// <summary>
    /// The unique ID of this golfer/round combination
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerRoundID")]
    public int? PlayerRoundId { get; init; }

    /// <summary>
    /// The number of the hole associated with these stats
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Number")]
    public int? Number { get; init; }

    /// <summary>
    /// The par of this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Par")]
    public int? Par { get; init; }

    /// <summary>
    /// The golfer's total strokes on the hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public int? Score { get; init; }

    /// <summary>
    /// The player's score on this hole (+/- par)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToPar")]
    public int? ToPar { get; init; }

    /// <summary>
    /// Indicates whether this player shot a hole-in-one on this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoleInOne")]
    public bool? HoleInOne { get; init; }

    /// <summary>
    /// Indicates whether this player shot a double eagle on this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleEagle")]
    public bool? DoubleEagle { get; init; }

    /// <summary>
    /// Indicates whether this player shot an eagle on this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Eagle")]
    public bool? Eagle { get; init; }

    /// <summary>
    /// Indicates whether this player shot a birdie on this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Birdie")]
    public bool? Birdie { get; init; }

    /// <summary>
    /// Indicates whether this player shot par on this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsPar")]
    public bool? IsPar { get; init; }

    /// <summary>
    /// Indicates whether this player shot a bogey on this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Bogey")]
    public bool? Bogey { get; init; }

    /// <summary>
    /// Indicates whether this player shot a double bogey on this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleBogey")]
    public bool? DoubleBogey { get; init; }

    /// <summary>
    /// Indicates whether this player shot worse than a double bogey on this hole
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorseThanDoubleBogey")]
    public bool? WorseThanDoubleBogey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
