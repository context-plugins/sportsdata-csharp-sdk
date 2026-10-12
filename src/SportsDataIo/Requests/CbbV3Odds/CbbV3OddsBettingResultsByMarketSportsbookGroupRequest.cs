using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Odds;

/// <summary>
/// The inputs of the CbbV3OddsBettingResultsByMarketSportsbookGroup operation.
/// </summary>
public sealed record CbbV3OddsBettingResultsByMarketSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// BettingMarketID of the market for which you would like to see resulted outcomes. Valid example ID &lt;code&gt;96401&lt;/code&gt;, &lt;code&gt;93518&lt;/code&gt;
    /// </summary>
    public required string MarketId { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }
}
