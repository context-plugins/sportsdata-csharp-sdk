using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Stats;

/// <summary>
/// The inputs of the MlbV3StatsBatterVsPitcherStats operation.
/// </summary>
public sealed record MlbV3StatsBatterVsPitcherStatsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Unique FantasyData Player ID.
    /// Example:&lt;code&gt;10000031&lt;/code&gt;.
    /// </summary>
    public required string Hitterid { get; init; }

    /// <summary>
    /// Unique FantasyData Player ID.
    /// Example:&lt;code&gt;10000618&lt;/code&gt;.
    /// </summary>
    public required string Pitcherid { get; init; }
}
