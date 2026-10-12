using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Stats;

/// <summary>
/// The inputs of the CfbV3StatsBoxScoreLiveFinal operation.
/// </summary>
public sealed record CfbV3StatsBoxScoreLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an CFB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;1148&lt;/code&gt; or &lt;code&gt;1149&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }
}
