using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Odds;

/// <summary>
/// The inputs of the NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup operation.
/// </summary>
public sealed record NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The ScoreID of an NFL score (game).  ScoreIDs can be found in the Scores API.  Valid entries are &lt;code&gt;16654&lt;/code&gt; or &lt;code&gt;16667&lt;/code&gt;
    /// </summary>
    public required string Scoreid { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }
}
