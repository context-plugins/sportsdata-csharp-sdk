using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record FightDetail
{
    /// <summary>
    /// Stats for each fighter in this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FightStats")]
    public IReadOnlyList<FightStat>? FightStats { get; init; }

    /// <summary>
    /// The unique ID of this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FightId")]
    public int? FightId { get; init; }

    /// <summary>
    /// The order of this fight on the fight card
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Order")]
    public int? Order { get; init; }

    /// <summary>
    /// Indicates the event's status. Possible values include: Scheduled; In Progress; Final; Suspended; Postponed; Canceled; NULL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The weight class this fight is taking place at
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WeightClass")]
    public string? WeightClass { get; init; }

    /// <summary>
    /// What segment of the card this fight is on (Main Card, Prelims, Early Prelims)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CardSegment")]
    public string? CardSegment { get; init; }

    /// <summary>
    /// The number of referee for this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Referee")]
    public string? Referee { get; init; }

    /// <summary>
    /// The number of rounds for this fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rounds")]
    public int? Rounds { get; init; }

    /// <summary>
    /// The time on the clock in seconds when the fight ended
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultClock")]
    public int? ResultClock { get; init; }

    /// <summary>
    /// The round when the fight ended
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultRound")]
    public int? ResultRound { get; init; }

    /// <summary>
    /// The way in which this fight ended (Possible values: No Contest; Decision; Submission; KO/TKO; Decision - Majority; Decision - Unanimous; Decision - Split; Draw; DQ)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultType")]
    public string? ResultType { get; init; }

    /// <summary>
    /// The unique ID of the fighter who won the fight
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WinnerId")]
    public int? WinnerId { get; init; }

    /// <summary>
    /// The fighters competing in this fight and their info (FighterID, FirstName, LastName, PreFightWins, PreFightLosses, PreFightDraws, PreFightNoContests, Winner, Moneyline)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fighters")]
    public IReadOnlyList<FighterInfo>? Fighters { get; init; }

    /// <summary>
    /// Indicates the fight is still active
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Active")]
    public bool? Active { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FightDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FightStats.ValueEquals(other.FightStats)
            && FightId.ValueEquals(other.FightId)
            && Order.ValueEquals(other.Order)
            && Status.ValueEquals(other.Status)
            && WeightClass.ValueEquals(other.WeightClass)
            && CardSegment.ValueEquals(other.CardSegment)
            && Referee.ValueEquals(other.Referee)
            && Rounds.ValueEquals(other.Rounds)
            && ResultClock.ValueEquals(other.ResultClock)
            && ResultRound.ValueEquals(other.ResultRound)
            && ResultType.ValueEquals(other.ResultType)
            && WinnerId.ValueEquals(other.WinnerId)
            && Fighters.ValueEquals(other.Fighters)
            && Active.ValueEquals(other.Active)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FightStats);
        hash.AddValue(FightId);
        hash.AddValue(Order);
        hash.AddValue(Status);
        hash.AddValue(WeightClass);
        hash.AddValue(CardSegment);
        hash.AddValue(Referee);
        hash.AddValue(Rounds);
        hash.AddValue(ResultClock);
        hash.AddValue(ResultRound);
        hash.AddValue(ResultType);
        hash.AddValue(WinnerId);
        hash.AddValue(Fighters);
        hash.AddValue(Active);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
