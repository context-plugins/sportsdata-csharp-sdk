using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV3Odds;

/// <summary>
/// The inputs of the GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroup operation.
/// </summary>
public sealed record GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.
    /// </summary>
    public required string Tournamentid { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }
}
