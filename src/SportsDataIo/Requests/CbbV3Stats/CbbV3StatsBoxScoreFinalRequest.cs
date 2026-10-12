using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Stats;

/// <summary>
/// The inputs of the CbbV3StatsBoxScoreFinal operation.
/// </summary>
public sealed record CbbV3StatsBoxScoreFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The GameID of an CBB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt; or &lt;code&gt;16905&lt;/code&gt;
    /// </summary>
    public required string Gameid { get; init; }
}
