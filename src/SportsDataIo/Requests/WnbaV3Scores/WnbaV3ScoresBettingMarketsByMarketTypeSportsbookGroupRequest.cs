using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroup operation.
/// </summary>
public sealed record WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets). Valid entries include: &lt;code&gt;12&lt;/code&gt;, &lt;code&gt;8&lt;/code&gt;, etc.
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
}
