using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Odds;

/// <summary>
/// The inputs of the MlbV3OddsPeriodGameOddsLineMovement operation.
/// </summary>
public sealed record MlbV3OddsPeriodGameOddsLineMovementRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an MLB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;51735&lt;/code&gt; or &lt;code&gt;51745&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }
}
