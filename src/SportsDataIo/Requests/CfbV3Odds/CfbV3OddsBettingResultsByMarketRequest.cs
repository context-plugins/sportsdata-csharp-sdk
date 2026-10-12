using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Odds;

/// <summary>
/// The inputs of the CfbV3OddsBettingResultsByMarket operation.
/// </summary>
public sealed record CfbV3OddsBettingResultsByMarketRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// BettingMarketID of the market for which you would like to see resulted outcomes. Valid example ID &lt;code&gt;17819&lt;/code&gt;
    /// </summary>
    public required string MarketId { get; init; }
}
