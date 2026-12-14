using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayByPlay
{
    /// <summary>
    /// The score object and other game details of the given game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public ScorePlayByPlay? Score { get; init; }

    /// <summary>
    /// The details of the quarters (including overtime periods) for the given game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quarters")]
    public IReadOnlyList<Quarter>? Quarters { get; init; }

    /// <summary>
    /// The list of plays for the given game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Plays")]
    public IReadOnlyList<Play>? Plays { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlayByPlay? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Score.ValueEquals(other.Score)
            && Quarters.ValueEquals(other.Quarters)
            && Plays.ValueEquals(other.Plays)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Score);
        hash.AddValue(Quarters);
        hash.AddValue(Plays);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
