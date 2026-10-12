using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Stats;

/// <summary>
/// The inputs of the MlbV3StatsPlayerSeasonSplitStats operation.
/// </summary>
public sealed record MlbV3StatsPlayerSeasonSplitStatsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season.
    /// &lt;br&gt;Examples: &lt;code&gt;2017&lt;/code&gt;, &lt;code&gt;2018&lt;/code&gt;.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// The desired split of stats. Currently, we support vs. Left/Right/Switch handed pitchers/hitters. Possible values are: &lt;code&gt;L&lt;/code&gt;, &lt;code&gt;R&lt;/code&gt; and &lt;code&gt;S&lt;/code&gt;
    /// </summary>
    public Split Split { get; init; } = Split.L;
}
