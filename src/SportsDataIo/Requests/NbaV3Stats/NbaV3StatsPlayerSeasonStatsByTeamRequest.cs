using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Stats;

/// <summary>
/// The inputs of the NbaV3StatsPlayerSeasonStatsByTeam operation.
/// </summary>
public sealed record NbaV3StatsPlayerSeasonStatsByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season.
    /// &lt;br&gt;Examples: &lt;code&gt;2015&lt;/code&gt;, &lt;code&gt;2016&lt;/code&gt;.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// The abbreviation of the requested team.
    /// &lt;br&gt;Examples: &lt;code&gt;MIA&lt;/code&gt;, &lt;code&gt;PHI&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
