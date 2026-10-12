using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.SoccerV4Stats;

/// <summary>
/// The inputs of the SoccerV4StatsBoxScoresDeltaByDate operation.
/// </summary>
public sealed record SoccerV4StatsBoxScoresDeltaByDateRequest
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
    /// The date of the game(s).
    /// &lt;br&gt;Examples: &lt;code&gt;2017-02-27&lt;/code&gt;, &lt;code&gt;2017-09-01&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }

    /// <summary>
    /// Only returns player statistics that have changed in the last X minutes.  You specify how many minutes in time to go back. Valid entries are:
    /// &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt; ... &lt;code&gt;all&lt;/code&gt;.
    /// </summary>
    public required string Minutes { get; init; }
}
