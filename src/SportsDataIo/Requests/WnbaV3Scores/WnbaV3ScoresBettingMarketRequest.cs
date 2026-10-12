using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresBettingMarket operation.
/// </summary>
public sealed record WnbaV3ScoresBettingMarketRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The MarketId of the desired market for which to pull all outcomes/bets. Valid entries include: &lt;code&gt;36&lt;/code&gt;, &lt;code&gt;342&lt;/code&gt;, etc.
    /// </summary>
    public required string MarketId { get; init; }
}
