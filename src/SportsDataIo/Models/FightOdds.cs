using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record FightOdds
{
    /// <summary>
    /// The unique ID of this FIghtOdd
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FightOddId")]
    public int? FightOddId { get; init; }

    /// <summary>
    /// The unique ID of this Sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookId")]
    public int? SportsbookId { get; init; }

    /// <summary>
    /// The name of Sportsbook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookName")]
    public string? SportsbookName { get; init; }

    /// <summary>
    /// The unique ID of this event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventId")]
    public int? EventId { get; init; }

    /// <summary>
    /// The unique ID of this Fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FightId")]
    public int? FightId { get; init; }

    /// <summary>
    /// The details of Fighter A
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FighterA")]
    public FighterFightOdds? FighterA { get; init; }

    /// <summary>
    /// The details of Fighter B
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FighterB")]
    public FighterFightOddsVariantGalshe? FighterB { get; init; }

    /// <summary>
    /// The sportsbook's moneyline for Fighter A
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FighterAMoneyline")]
    public int? FighterAMoneyline { get; init; }

    /// <summary>
    /// The sportsbook's moneyline for Fighter B
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FighterBMoneyline")]
    public int? FighterBMoneyline { get; init; }

    /// <summary>
    /// The timestamp of when these odds were first created based on US Eastern Time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The timestamp of when these odds were last updated (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The URL for the sportsbook event
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SportsbookUrl")]
    public string? SportsbookUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
