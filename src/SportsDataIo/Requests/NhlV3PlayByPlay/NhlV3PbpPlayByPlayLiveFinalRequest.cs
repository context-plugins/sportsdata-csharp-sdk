using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NhlV3PlayByPlay;

/// <summary>
/// The inputs of the NhlV3PbpPlayByPlayLiveFinal operation.
/// </summary>
public sealed record NhlV3PbpPlayByPlayLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt; or &lt;code&gt;16905&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }
}
