using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Conference
{
    /// <summary>
    /// The unique ID of the team's conference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceID")]
    public int? ConferenceId { get; init; }

    /// <summary>
    /// The name of the team's conference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The teams that play within this conference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Teams")]
    public IReadOnlyList<TeamCfbApi>? Teams { get; init; }

    /// <summary>
    /// The name of the team's parent conference (e.g. SEC, Big Ten, etc)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConferenceName")]
    public string? ConferenceName { get; init; }

    /// <summary>
    /// The name of the team's division (e.g. East; West; Atlantic; etc). Note: Not all conferences have divisons
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DivisionName")]
    public string? DivisionName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Conference? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConferenceId.ValueEquals(other.ConferenceId)
            && Name.ValueEquals(other.Name)
            && Teams.ValueEquals(other.Teams)
            && ConferenceName.ValueEquals(other.ConferenceName)
            && DivisionName.ValueEquals(other.DivisionName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConferenceId);
        hash.AddValue(Name);
        hash.AddValue(Teams);
        hash.AddValue(ConferenceName);
        hash.AddValue(DivisionName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
