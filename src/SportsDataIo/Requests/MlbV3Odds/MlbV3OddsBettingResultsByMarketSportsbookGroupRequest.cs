using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Odds;

/// <summary>
/// The inputs of the MlbV3OddsBettingResultsByMarketSportsbookGroup operation.
/// </summary>
public sealed record MlbV3OddsBettingResultsByMarketSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The MarketId of the desired market for which to pull all outcomes/bets. Valid IDs include &lt;code&gt;837872&lt;/code&gt;, &lt;code&gt;841068&lt;/code&gt;
    /// </summary>
    public required string MarketId { get; init; }

    /// <summary>
    /// The name of the sportsbook group that will filter outcomes.
    /// </summary>
    public required string SportsbookGroup { get; init; }
}
