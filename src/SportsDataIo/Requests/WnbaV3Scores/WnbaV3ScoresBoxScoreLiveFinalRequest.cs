using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresBoxScoreLiveFinal operation.
/// </summary>
public sealed record WnbaV3ScoresBoxScoreLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an WNBA game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;1686&lt;/code&gt;, &lt;code&gt;1899&lt;/code&gt;, etc.
    /// </summary>
    public required string Gameid { get; init; }
}
