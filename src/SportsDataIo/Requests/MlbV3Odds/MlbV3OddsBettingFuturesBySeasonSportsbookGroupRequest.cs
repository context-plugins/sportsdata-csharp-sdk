using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Odds;

/// <summary>
/// The inputs of the MlbV3OddsBettingFuturesBySeasonSportsbookGroup operation.
/// </summary>
public sealed record MlbV3OddsBettingFuturesBySeasonSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2020&lt;/code&gt;, &lt;code&gt;2020PRE&lt;/code&gt;, &lt;code&gt;2020POST&lt;/code&gt;, &lt;code&gt;2020STAR&lt;/code&gt;, &lt;code&gt;2021&lt;/code&gt;, etc.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// The name of the sportsbook group that will filter outcomes.
    /// </summary>
    public required string SportsbookGroup { get; init; }
}
