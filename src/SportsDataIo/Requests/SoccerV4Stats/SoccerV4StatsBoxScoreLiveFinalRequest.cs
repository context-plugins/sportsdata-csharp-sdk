using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.SoccerV4Stats;

/// <summary>
/// The inputs of the SoccerV4StatsBoxScoreLiveFinal operation.
/// </summary>
public sealed record SoccerV4StatsBoxScoreLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// An indication of a soccer competition/league. This value can be the CompetitionId or the Competition Key. Possible values include: &lt;code&gt;EPL&lt;/code&gt;, &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;MLS&lt;/code&gt;, &lt;code&gt;8&lt;/code&gt;, etc.
    /// </summary>
    public required string Competition { get; init; }

    /// <summary>
    /// The GameID of a Soccer game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;702&lt;/code&gt;, &lt;code&gt;1274&lt;/code&gt;, etc.
    /// </summary>
    public required string Gameid { get; init; }
}
