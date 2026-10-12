using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Odds;

/// <summary>
/// The inputs of the NflV3OddsBettingSplitsByBettingMarket operation.
/// </summary>
public sealed record NflV3OddsBettingSplitsByBettingMarketRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The BettingMarketID of the market you would like to get splits for. Note that markets we do not have split information on will return an empty response.
    /// </summary>
    public required string MarketId { get; init; }
}
