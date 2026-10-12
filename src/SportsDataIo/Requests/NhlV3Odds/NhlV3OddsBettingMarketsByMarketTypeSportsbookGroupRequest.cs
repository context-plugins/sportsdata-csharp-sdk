using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3Odds;

/// <summary>
/// The inputs of the NhlV3OddsBettingMarketsByMarketTypeSportsbookGroup operation.
/// </summary>
public sealed record NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets). Valid entries include: &lt;code&gt;134&lt;/code&gt;, &lt;code&gt;155&lt;/code&gt;, etc.
    /// </summary>
    public required string EventId { get; init; }

    /// <summary>
    /// The Market Type ID of the desired MarketTypes to pull. Some common types include:
    /// &lt;code&gt;1&lt;/code&gt; for <c>Game Lines</c>
    /// &lt;code&gt;2&lt;/code&gt; for <c>Player Props</c>
    /// &lt;code&gt;3&lt;/code&gt; for <c>Team Props</c>
    /// &lt;code&gt;6&lt;/code&gt; for <c>Game Props</c>
    /// </summary>
    public required string MarketTypeId { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }

    /// <summary>
    /// This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;
    /// </summary>
    public Include Include { get; init; } = Include.Available;
}
