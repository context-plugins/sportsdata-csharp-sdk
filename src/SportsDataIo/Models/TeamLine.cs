using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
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

    public virtual bool Equals(TeamLine? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TeamId.ValueEquals(other.TeamId)
            && Key.ValueEquals(other.Key)
            && FullName.ValueEquals(other.FullName)
            && EvenStrengthLines.ValueEquals(other.EvenStrengthLines)
            && PowerPlayLines.ValueEquals(other.PowerPlayLines)
            && ShortHandedLines.ValueEquals(other.ShortHandedLines)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TeamId);
        hash.AddValue(Key);
        hash.AddValue(FullName);
        hash.AddValue(EvenStrengthLines);
        hash.AddValue(PowerPlayLines);
        hash.AddValue(ShortHandedLines);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
