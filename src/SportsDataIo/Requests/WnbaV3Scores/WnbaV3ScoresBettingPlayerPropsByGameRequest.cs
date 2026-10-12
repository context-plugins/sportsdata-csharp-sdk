using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresBettingPlayerPropsByGame operation.
/// </summary>
public sealed record WnbaV3ScoresBettingPlayerPropsByGameRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The unique GameID of the game in question.
    /// </summary>
    public required string GameId { get; init; }
}
