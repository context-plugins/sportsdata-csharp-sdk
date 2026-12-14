using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using SportsDataIo.Core.Extensions;
using SportsDataIo.Core.Models;

namespace SportsDataIo.Models;

public record Area
{
    /// <summary>
    /// The unique ID of the area
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AreaId")]
    public int? AreaId { get; init; }

    /// <summary>
    /// The 3-digit country or continent code where the area is located
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountryCode")]
    public string? CountryCode { get; init; }

    /// <summary>
    /// The display name of the area
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The competitions that are associated with and/or played in the area
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Competitions")]
    public IReadOnlyList<Competition>? Competitions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Area? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AreaId.ValueEquals(other.AreaId)
            && CountryCode.ValueEquals(other.CountryCode)
            && Name.ValueEquals(other.Name)
            && Competitions.ValueEquals(other.Competitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AreaId);
        hash.AddValue(CountryCode);
        hash.AddValue(Name);
        hash.AddValue(Competitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
