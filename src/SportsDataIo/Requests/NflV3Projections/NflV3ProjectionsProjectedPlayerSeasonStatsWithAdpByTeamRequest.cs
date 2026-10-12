using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Projections;

/// <summary>
/// The inputs of the NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeam operation.
/// </summary>
public sealed record NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season and the season type. If no season type is provided, then the default is regular season.
    ///           &lt;br&gt;Examples: &lt;code&gt;2015REG&lt;/code&gt;, &lt;code&gt;2015PRE&lt;/code&gt;, &lt;code&gt;2015POST&lt;/code&gt;.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// Abbreviation of the team. Example: &lt;code&gt;WAS&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
