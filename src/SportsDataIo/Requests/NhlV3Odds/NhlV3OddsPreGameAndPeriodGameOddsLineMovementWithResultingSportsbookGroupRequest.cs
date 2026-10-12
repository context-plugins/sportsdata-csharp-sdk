using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3Odds;

/// <summary>
/// The inputs of the NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup operation.
/// </summary>
public sealed record NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;13096&lt;/code&gt; or &lt;code&gt;13110&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }

    /// <summary>
    /// The name of the Sportsbook grouping.
    /// &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;
    /// </summary>
    public required string Sportsbookgroup { get; init; }
}
