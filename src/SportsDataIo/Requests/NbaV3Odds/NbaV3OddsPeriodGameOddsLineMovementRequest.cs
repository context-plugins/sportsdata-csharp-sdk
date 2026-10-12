using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3Odds;

/// <summary>
/// The inputs of the NbaV3OddsPeriodGameOddsLineMovement operation.
/// </summary>
public sealed record NbaV3OddsPeriodGameOddsLineMovementRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an NBA game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;12780&lt;/code&gt; or &lt;code&gt;12781&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }
}
