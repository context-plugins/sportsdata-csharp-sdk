using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3Odds;

/// <summary>
/// The inputs of the NhlV3OddsBettingResultsByMarket operation.
/// </summary>
public sealed record NhlV3OddsBettingResultsByMarketRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The MarketId of the desired market for which to pull all outcomes/bets.
    /// </summary>
    public required string MarketId { get; init; }
}
