using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Odds;

/// <summary>
/// The inputs of the CfbV3OddsBettingSplitsByBettingMarket operation.
/// </summary>
public sealed record CfbV3OddsBettingSplitsByBettingMarketRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The MarketId of the desired market for which to pull splits.
    /// </summary>
    public required string MarketId { get; init; }
}
