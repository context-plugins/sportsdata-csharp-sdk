using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Odds;

/// <summary>
/// The inputs of the NbaV3OddsBettingSplitsByBettingMarket operation.
/// </summary>
public sealed record NbaV3OddsBettingSplitsByBettingMarketRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The MarketId of the desired market for which to pull splits. MarketIds are pulled from the Betting Markets endpoints.
    /// </summary>
    public required string MarketId { get; init; }
}
