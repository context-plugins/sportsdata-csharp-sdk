using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Stats;

/// <summary>
/// The inputs of the NflV3StatsBoxScoreLiveFinal operation.
/// </summary>
public sealed record NflV3StatsBoxScoreLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The ScoreID of the game. Possible values include: &lt;code&gt;16247&lt;/code&gt;, &lt;code&gt;16245&lt;/code&gt;, etc.
    /// </summary>
    public required string Scoreid { get; init; }
}
