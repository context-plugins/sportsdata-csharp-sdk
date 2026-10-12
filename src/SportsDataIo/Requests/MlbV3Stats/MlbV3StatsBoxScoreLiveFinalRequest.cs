using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Stats;

/// <summary>
/// The inputs of the MlbV3StatsBoxScoreLiveFinal operation.
/// </summary>
public sealed record MlbV3StatsBoxScoreLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an MLB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt; or &lt;code&gt;16905&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }
}
