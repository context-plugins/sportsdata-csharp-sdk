using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Stats;

/// <summary>
/// The inputs of the CfbV3StatsPlayerSeasonStatsByTeam operation.
/// </summary>
public sealed record CfbV3StatsPlayerSeasonStatsByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2017&lt;/code&gt;, &lt;code&gt;2017POST&lt;/code&gt;, &lt;code&gt;2018&lt;/code&gt;.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// The abbreviation of the requested team.
    ///           &lt;br&gt;Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
