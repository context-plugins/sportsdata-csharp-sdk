using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.SoccerV4Odds;

/// <summary>
/// The inputs of the SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroup operation.
/// </summary>
public sealed record SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// An indication of a soccer competition/league. This value can be the CompetitionId or the Competition Key. Possible values include: &lt;code&gt;EPL&lt;/code&gt;, &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;MLS&lt;/code&gt;, &lt;code&gt;8&lt;/code&gt;, etc.
    /// </summary>
    public required string Competition { get; init; }

    /// <summary>
    /// The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets).
    /// </summary>
    public required string EventId { get; init; }

    /// <summary>
    /// The Market Type ID of the desired MarketTypes to pull. Some common types include: &lt;code&gt;1&lt;/code&gt; for Game Lines, &lt;code&gt;2&lt;/code&gt; for Player Props, &lt;code&gt;3&lt;/code&gt; for Team Props, &lt;code&gt;6&lt;/code&gt; for Game Props
    /// </summary>
    public required string MarketTypeId { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }
}
