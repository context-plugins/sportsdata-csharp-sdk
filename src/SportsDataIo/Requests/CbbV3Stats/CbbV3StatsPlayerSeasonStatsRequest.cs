using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Stats;

/// <summary>
/// The inputs of the CbbV3StatsPlayerSeasonStats operation.
/// </summary>
public sealed record CbbV3StatsPlayerSeasonStatsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;.
    /// </summary>
    public required string Season { get; init; }
}
