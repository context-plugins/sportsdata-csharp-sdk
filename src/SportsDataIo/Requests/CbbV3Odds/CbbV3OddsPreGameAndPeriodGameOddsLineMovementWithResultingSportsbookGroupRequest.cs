using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Odds;

/// <summary>
/// The inputs of the CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup operation.
/// </summary>
public sealed record CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an CBB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;17775&lt;/code&gt; or &lt;code&gt;17776&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }
}
