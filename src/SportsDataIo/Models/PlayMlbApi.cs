using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record PlayMlbApi
{
    /// <summary>
    /// The unique ID of the play assigned by SportsDataIO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayID")]
    public int? PlayId { get; init; }

    /// <summary>
    /// The unique ID associated with this specific inning in which the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningID")]
    public int? InningId { get; init; }

    /// <summary>
    /// The inning number in which the particular play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningNumber")]
    public int? InningNumber { get; init; }

    /// <summary>
    /// The inning half that the game is currently in; or the inning half in which the game ended (possible values: T; B; E: M: NULL)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningHalf")]
    public string? InningHalf { get; init; }

    /// <summary>
    /// The order in which plays occurred in a game
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlayNumber")]
    public int? PlayNumber { get; init; }

    /// <summary>
    /// The batter number in the inning where the play occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InningBatterNumber")]
    public int? InningBatterNumber { get; init; }

    /// <summary>
    /// Number of runs scored by the away team on this specific play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AwayTeamRuns")]
    public int? AwayTeamRuns { get; init; }

    /// <summary>
    /// Number of runs scored by the home team on this specific play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HomeTeamRuns")]
    public int? HomeTeamRuns { get; init; }

    /// <summary>
    /// The unique PlayerID of the hitter involved with the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HitterID")]
    public int? HitterId { get; init; }

    /// <summary>
    /// The PlayerID of the pitcher involved in the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitcherID")]
    public int? PitcherId { get; init; }

    /// <summary>
    /// The TeamID of the hitter's team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HitterTeamID")]
    public int? HitterTeamId { get; init; }

    /// <summary>
    /// The ID of the pitcher's team
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitcherTeamID")]
    public int? PitcherTeamId { get; init; }

    /// <summary>
    /// The first and last name of the hitter involved in the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HitterName")]
    public string? HitterName { get; init; }

    /// <summary>
    /// The full name of the pitcher involved in the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitcherName")]
    public string? PitcherName { get; init; }

    /// <summary>
    /// The throwing hand of the pitcher in which the play occurred. (right or left)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitcherThrowHand")]
    public string? PitcherThrowHand { get; init; }

    /// <summary>
    /// The batter's handedness for which the play occurred. (R; L; S)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HitterBatHand")]
    public string? HitterBatHand { get; init; }

    /// <summary>
    /// TheÂ position of the player in which the play occrred. (e.g. P;C;1B; SS; OF)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HitterPosition")]
    public string? HitterPosition { get; init; }

    /// <summary>
    /// The number of outs in which the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Outs")]
    public int? Outs { get; init; }

    /// <summary>
    /// The number of balls in the count in which the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Balls")]
    public int? Balls { get; init; }

    /// <summary>
    /// The number of strikes in the count in which the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Strikes")]
    public int? Strikes { get; init; }

    /// <summary>
    /// The number of pitches in the at bat in which the play occurred
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PitchNumberThisAtBat")]
    public int? PitchNumberThisAtBat { get; init; }

    /// <summary>
    /// The result of the play. Possible values include: Batter's Interference, Bunted into Double Play, Catcher's Interference, Double, Error, Fielder's Choice, Fly into Double Play, Fly Out, Foul Out, Fouled into Double Play, Ground into Double Play, Ground Out, Hit by Pitch, Home Run, Infield Fly Out, Intentional Walk, Line into Double Play, Lineout, Pop Out, Popped into Double Play, Sacrifice, Sacrifice Fly, Single, Strikeout Bunting, Strikeout Looking, Strikeout Swinging, Triple, Triple Play, Walk, Stolen Base, Caught Stealing, Passed Ball, Wild Pitch, Pick Off, Balk, Error, Fielders Indifference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Result")]
    public string? Result { get; init; }

    /// <summary>
    /// The number of outs recorded on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfOutsOnPlay")]
    public int? NumberOfOutsOnPlay { get; init; }

    /// <summary>
    /// The number of runs batted in on the play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RunsBattedIn")]
    public int? RunsBattedIn { get; init; }

    /// <summary>
    /// Whether this plate appearance resulted in an at bat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AtBat")]
    public bool? AtBat { get; init; }

    /// <summary>
    /// Whether the play resulted with a strikeout (returns true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Strikeout")]
    public bool? Strikeout { get; init; }

    /// <summary>
    /// Indicates whether the play resulted in a walk for the hitter (returns true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Walk")]
    public bool? Walk { get; init; }

    /// <summary>
    /// Whether this play resulted in a hit (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hit")]
    public bool? Hit { get; init; }

    /// <summary>
    /// Whether this play resutled in an out (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Out")]
    public bool? Out { get; init; }

    /// <summary>
    /// Whether the play resulted in a sacrifice (returns true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sacrifice")]
    public bool? Sacrifice { get; init; }

    /// <summary>
    /// Whether this play resulted in an error (true/false)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Error")]
    public bool? Error { get; init; }

    /// <summary>
    /// The database generated timestamp of when this record was last updated (in US Eastern Time)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Updated")]
    public string? Updated { get; init; }

    /// <summary>
    /// The description of the play for display purposes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The details of the pitches associated with this play
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pitches")]
    public IReadOnlyList<Pitch>? Pitches { get; init; }

    /// <summary>
    /// The PlayerID of the player on first as a result of the play (post-play)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Runner1ID")]
    public int? Runner1Id { get; init; }

    /// <summary>
    /// The PlayerID of the player on second as a result of the play (post-play)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Runner2ID")]
    public int? Runner2Id { get; init; }

    /// <summary>
    /// The PlayerID of the player on third as a result of the play (post-play)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Runner3ID")]
    public int? Runner3Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PlayMlbApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlayId.ValueEquals(other.PlayId)
            && InningId.ValueEquals(other.InningId)
            && InningNumber.ValueEquals(other.InningNumber)
            && InningHalf.ValueEquals(other.InningHalf)
            && PlayNumber.ValueEquals(other.PlayNumber)
            && InningBatterNumber.ValueEquals(other.InningBatterNumber)
            && AwayTeamRuns.ValueEquals(other.AwayTeamRuns)
            && HomeTeamRuns.ValueEquals(other.HomeTeamRuns)
            && HitterId.ValueEquals(other.HitterId)
            && PitcherId.ValueEquals(other.PitcherId)
            && HitterTeamId.ValueEquals(other.HitterTeamId)
            && PitcherTeamId.ValueEquals(other.PitcherTeamId)
            && HitterName.ValueEquals(other.HitterName)
            && PitcherName.ValueEquals(other.PitcherName)
            && PitcherThrowHand.ValueEquals(other.PitcherThrowHand)
            && HitterBatHand.ValueEquals(other.HitterBatHand)
            && HitterPosition.ValueEquals(other.HitterPosition)
            && Outs.ValueEquals(other.Outs)
            && Balls.ValueEquals(other.Balls)
            && Strikes.ValueEquals(other.Strikes)
            && PitchNumberThisAtBat.ValueEquals(other.PitchNumberThisAtBat)
            && Result.ValueEquals(other.Result)
            && NumberOfOutsOnPlay.ValueEquals(other.NumberOfOutsOnPlay)
            && RunsBattedIn.ValueEquals(other.RunsBattedIn)
            && AtBat.ValueEquals(other.AtBat)
            && Strikeout.ValueEquals(other.Strikeout)
            && Walk.ValueEquals(other.Walk)
            && Hit.ValueEquals(other.Hit)
            && Out.ValueEquals(other.Out)
            && Sacrifice.ValueEquals(other.Sacrifice)
            && Error.ValueEquals(other.Error)
            && Updated.ValueEquals(other.Updated)
            && Description.ValueEquals(other.Description)
            && Pitches.ValueEquals(other.Pitches)
            && Runner1Id.ValueEquals(other.Runner1Id)
            && Runner2Id.ValueEquals(other.Runner2Id)
            && Runner3Id.ValueEquals(other.Runner3Id)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlayId);
        hash.AddValue(InningId);
        hash.AddValue(InningNumber);
        hash.AddValue(InningHalf);
        hash.AddValue(PlayNumber);
        hash.AddValue(InningBatterNumber);
        hash.AddValue(AwayTeamRuns);
        hash.AddValue(HomeTeamRuns);
        hash.AddValue(HitterId);
        hash.AddValue(PitcherId);
        hash.AddValue(HitterTeamId);
        hash.AddValue(PitcherTeamId);
        hash.AddValue(HitterName);
        hash.AddValue(PitcherName);
        hash.AddValue(PitcherThrowHand);
        hash.AddValue(HitterBatHand);
        hash.AddValue(HitterPosition);
        hash.AddValue(Outs);
        hash.AddValue(Balls);
        hash.AddValue(Strikes);
        hash.AddValue(PitchNumberThisAtBat);
        hash.AddValue(Result);
        hash.AddValue(NumberOfOutsOnPlay);
        hash.AddValue(RunsBattedIn);
        hash.AddValue(AtBat);
        hash.AddValue(Strikeout);
        hash.AddValue(Walk);
        hash.AddValue(Hit);
        hash.AddValue(Out);
        hash.AddValue(Sacrifice);
        hash.AddValue(Error);
        hash.AddValue(Updated);
        hash.AddValue(Description);
        hash.AddValue(Pitches);
        hash.AddValue(Runner1Id);
        hash.AddValue(Runner2Id);
        hash.AddValue(Runner3Id);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
