using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresPreGameOddsLineMovement operation.
/// </summary>
public sealed record WnbaV3ScoresPreGameOddsLineMovementRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The unique GameID of the game for which to pull data.
    /// </summary>
    public required string Gameid { get; init; }
}
