using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NbaV3PlayByPlay;

/// <summary>
/// The inputs of the NbaV3PbpPlayByPlayLiveFinal operation.
/// </summary>
public sealed record NbaV3PbpPlayByPlayLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an NBA game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt;, &lt;code&gt;16905&lt;/code&gt;, etc.
    /// </summary>
    public required string Gameid { get; init; }
}
