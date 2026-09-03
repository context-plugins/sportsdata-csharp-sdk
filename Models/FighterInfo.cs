using System.Text.Json.Serialization;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record FighterInfo
{
    /// <summary>
    /// The unique ID of this fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FighterId")]
    public int? FighterId { get; init; }

    /// <summary>
    /// The first name of the fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FirstName")]
    public string? FirstName { get; init; }

    /// <summary>
    /// The last name of the fighter
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastName")]
    public string? LastName { get; init; }

    /// <summary>
    /// The fighter's win total prior to the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreFightWins")]
    public int? PreFightWins { get; init; }

    /// <summary>
    /// The fighter's loss total prior to the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreFightLosses")]
    public int? PreFightLosses { get; init; }

    /// <summary>
    /// The fighter's draw total prior to the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreFightDraws")]
    public int? PreFightDraws { get; init; }

    /// <summary>
    /// The fighter's no contest total prior to the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreFightNoContests")]
    public int? PreFightNoContests { get; init; }

    /// <summary>
    /// Indicates if this fighter won the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Winner")]
    public bool? Winner { get; init; }

    /// <summary>
    /// Moneyline for the fighter's odds to win the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Moneyline")]
    public int? Moneyline { get; init; }

    /// <summary>
    /// Indicates the fighter is still listed for this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
