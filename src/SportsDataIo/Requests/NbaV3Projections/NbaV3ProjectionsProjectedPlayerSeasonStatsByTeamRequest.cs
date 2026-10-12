using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Projections;

/// <summary>
/// The inputs of the NbaV3ProjectionsProjectedPlayerSeasonStatsByTeam operation.
/// </summary>
public sealed record NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// The abbreviation of the requested team.
    /// &lt;br&gt;Examples: &lt;code&gt;MIA&lt;/code&gt;, &lt;code&gt;PHI&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
