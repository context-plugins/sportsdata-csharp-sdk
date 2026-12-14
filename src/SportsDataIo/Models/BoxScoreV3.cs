using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record BoxScoreV3
{
    /// <summary>
    /// The Score object related to this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Score")]
    public ScoreBoxScoreV3? Score { get; init; }

    /// <summary>
    /// The Quarters objects related to this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quarters")]
    public IReadOnlyList<Quarter>? Quarters { get; init; }

    /// <summary>
    /// The TeamGame objects related to this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TeamGames")]
    public IReadOnlyList<TeamGame>? TeamGames { get; init; }

    /// <summary>
    /// The PlayerGame objects related to this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayerGames")]
    public IReadOnlyList<PlayerGame>? PlayerGames { get; init; }

    /// <summary>
    /// The FantasyDefenseGame objects related to this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FantasyDefenseGames")]
    public IReadOnlyList<FantasyDefenseGame>? FantasyDefenseGames { get; init; }

    /// <summary>
    /// The ScoringPlay objects related to this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringPlays")]
    public IReadOnlyList<ScoringPlay>? ScoringPlays { get; init; }

    /// <summary>
    /// The ScoringDetail objects related to this game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringDetails")]
    public IReadOnlyList<ScoringDetail>? ScoringDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BoxScoreV3? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Score.ValueEquals(other.Score)
            && Quarters.ValueEquals(other.Quarters)
            && TeamGames.ValueEquals(other.TeamGames)
            && PlayerGames.ValueEquals(other.PlayerGames)
            && FantasyDefenseGames.ValueEquals(other.FantasyDefenseGames)
            && ScoringPlays.ValueEquals(other.ScoringPlays)
            && ScoringDetails.ValueEquals(other.ScoringDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Score);
        hash.AddValue(Quarters);
        hash.AddValue(TeamGames);
        hash.AddValue(PlayerGames);
        hash.AddValue(FantasyDefenseGames);
        hash.AddValue(ScoringPlays);
        hash.AddValue(ScoringDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
