using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV2;

/// <summary>
/// The inputs of the GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournament operation.
/// </summary>
public sealed record GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;78&lt;/code&gt;, &lt;code&gt;79&lt;/code&gt;, &lt;code&gt;80&lt;/code&gt;, etc.
    /// </summary>
    public required string Tournamentid { get; init; }
}
