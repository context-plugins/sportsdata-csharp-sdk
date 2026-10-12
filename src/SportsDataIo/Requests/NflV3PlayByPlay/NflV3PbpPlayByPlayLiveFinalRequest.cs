using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3PlayByPlay;

/// <summary>
/// The inputs of the NflV3PbpPlayByPlayLiveFinal operation.
/// </summary>
public sealed record NflV3PbpPlayByPlayLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of a NFL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt; or &lt;code&gt;16905&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }
}
