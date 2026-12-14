using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Play
{
    /// <summary>
    /// The unique ID of the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayID")]
    public int? PlayId { get; init; }

    /// <summary>
    /// The unique ID of the quarter in which the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterID")]
    public int? QuarterId { get; init; }

    /// <summary>
    /// The name of the quarter in which the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuarterName")]
    public string? QuarterName { get; init; }

    /// <summary>
    /// The order in which this play and/or event happened over the course of the game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sequence")]
    public int? Sequence { get; init; }

    /// <summary>
    /// The minutes of the time remaining in the Quarter, when this play occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingMinutes")]
    public int? TimeRemainingMinutes { get; init; }

    /// <summary>
    /// The seconds of the time remaining in the Quarter, when this play occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TimeRemainingSeconds")]
    public int? TimeRemainingSeconds { get; init; }

    /// <summary>
    /// The estimated timestamp of when this Play occurred on the field. Please note that we do not have scouts at the venue; so this is an estimate based on our TV feed and estimated TV feed delay
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayTime")]
    public string? PlayTime { get; init; }

    /// <summary>
    /// The database generated timestamp of when this Play was last updated (in US Eastern time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The database generated timestamp of when this Play was first created (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the team that completed the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Team")]
    public string? Team { get; init; }

    /// <summary>
    /// The abbreviation [Key] of the opponent of the team that this play relates to
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Opponent")]
    public string? Opponent { get; init; }

    /// <summary>
    /// The Down when this Play occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Down")]
    public int? Down { get; init; }

    /// <summary>
    /// The yards to go for a first down. Note: this can be any positive number or "Goal"
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Distance")]
    public int? Distance { get; init; }

    /// <summary>
    /// the yard line of the ball's current position on the field when this play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YardLine")]
    public int? YardLine { get; init; }

    /// <summary>
    /// The team's side of the field that the ball is on when the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YardLineTerritory")]
    public string? YardLineTerritory { get; init; }

    /// <summary>
    /// The number of yards to go to reach the end zone at the start of the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YardsToEndZone")]
    public int? YardsToEndZone { get; init; }

    /// <summary>
    /// The Type of Play that occurred (possible values: Rush, PassCompleted, PassIncomplete, PassIntercepted, TwoPointConversion, Punt, Kickoff, FieldGoal, ExtraPoint, Fumble, Penalty, Sack, Timeout, Period)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The number of yards gained or lost on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("YardsGained")]
    public int? YardsGained { get; init; }

    /// <summary>
    /// The description of the Play.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates whether this Play was a scoring play.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsScoringPlay")]
    public bool? IsScoringPlay { get; init; }

    /// <summary>
    /// The details of the scoring play attached to this play (if any).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoringPlay")]
    public ScoringPlayPlay? ScoringPlay { get; init; }

    /// <summary>
    /// The list of player stats accumulated during the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayStats")]
    public IReadOnlyList<PlayStat>? PlayStats { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Play? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlayId.ValueEquals(other.PlayId)
            && QuarterId.ValueEquals(other.QuarterId)
            && QuarterName.ValueEquals(other.QuarterName)
            && Sequence.ValueEquals(other.Sequence)
            && TimeRemainingMinutes.ValueEquals(other.TimeRemainingMinutes)
            && TimeRemainingSeconds.ValueEquals(other.TimeRemainingSeconds)
            && PlayTime.ValueEquals(other.PlayTime)
            && Updated.ValueEquals(other.Updated)
            && Created.ValueEquals(other.Created)
            && Team.ValueEquals(other.Team)
            && Opponent.ValueEquals(other.Opponent)
            && Down.ValueEquals(other.Down)
            && Distance.ValueEquals(other.Distance)
            && YardLine.ValueEquals(other.YardLine)
            && YardLineTerritory.ValueEquals(other.YardLineTerritory)
            && YardsToEndZone.ValueEquals(other.YardsToEndZone)
            && Type.ValueEquals(other.Type)
            && YardsGained.ValueEquals(other.YardsGained)
            && Description.ValueEquals(other.Description)
            && IsScoringPlay.ValueEquals(other.IsScoringPlay)
            && ScoringPlay.ValueEquals(other.ScoringPlay)
            && PlayStats.ValueEquals(other.PlayStats)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlayId);
        hash.AddValue(QuarterId);
        hash.AddValue(QuarterName);
        hash.AddValue(Sequence);
        hash.AddValue(TimeRemainingMinutes);
        hash.AddValue(TimeRemainingSeconds);
        hash.AddValue(PlayTime);
        hash.AddValue(Updated);
        hash.AddValue(Created);
        hash.AddValue(Team);
        hash.AddValue(Opponent);
        hash.AddValue(Down);
        hash.AddValue(Distance);
        hash.AddValue(YardLine);
        hash.AddValue(YardLineTerritory);
        hash.AddValue(YardsToEndZone);
        hash.AddValue(Type);
        hash.AddValue(YardsGained);
        hash.AddValue(Description);
        hash.AddValue(IsScoringPlay);
        hash.AddValue(ScoringPlay);
        hash.AddValue(PlayStats);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
