using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Odds;

/// <summary>
/// The inputs of the NbaV3OddsBettingResultsByMarketSportsbookGroup operation.
/// </summary>
public sealed record NbaV3OddsBettingResultsByMarketSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The MarketId of the desired market for which to pull all outcomes/bets. Valid entries include: &lt;code&gt;406451&lt;/code&gt;, &lt;code&gt;404168&lt;/code&gt;, etc.
    /// </summary>
    public required string MarketId { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }
}
