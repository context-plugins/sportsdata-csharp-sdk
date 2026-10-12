using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Odds;

/// <summary>
/// The inputs of the CbbV3OddsBettingSplitsByBettingMarket operation.
/// </summary>
public sealed record CbbV3OddsBettingSplitsByBettingMarketRequest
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
