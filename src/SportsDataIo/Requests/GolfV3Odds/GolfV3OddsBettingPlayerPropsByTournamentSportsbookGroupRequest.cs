using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV3Odds;

/// <summary>
/// The inputs of the GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroup operation.
/// </summary>
public sealed record GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The TournamentID of the desired tournament for which to pull all betting markets (includes outcomes/bets).
    /// </summary>
    public required string Tournamentid { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }

    /// <summary>
    /// This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;
    /// <para>
    /// &lt;b&gt;Important Note:&lt;/b&gt; the default parameter of available is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;
    /// </para>
    /// <para>
    /// Possible values include: &lt;br&gt;&lt;br&gt;
    /// &lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;
    /// &lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;
    /// </para>
    /// </summary>
    public Include Include { get; init; } = Include.Available;
}
