using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Stats;

/// <summary>
/// The inputs of the NflV3StatsBoxScoresDeltaByWeek operation.
/// </summary>
public sealed record NflV3StatsBoxScoresDeltaByWeekRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season and the season type. If no season type is provided, then the default is regular season.
    ///           &lt;br&gt;Examples: &lt;code&gt;2015REG&lt;/code&gt;, &lt;code&gt;2015PRE&lt;/code&gt;, &lt;code&gt;2015POST&lt;/code&gt;.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// Week of the season. Valid values are as follows: Preseason 0 to 4, Regular Season 1 to 17, Postseason 1 to 4.
    ///           Example: &lt;code&gt;1&lt;/code&gt;
    /// </summary>
    public required string Week { get; init; }

    /// <summary>
    /// The subcategory of players to include in the returned PlayerGame records. Possible values include:&lt;br&gt;&lt;br&gt;
    /// &lt;code&gt;all&lt;/code&gt; Returns all players&lt;br&gt;
    /// &lt;code&gt;fantasy&lt;/code&gt; Returns traditional fantasy players (QB, RB, WR, TE, K, DST)&lt;br&gt;
    /// &lt;code&gt;idp&lt;/code&gt; Returns traditional fantasy players and IDP players.
    /// </summary>
    public Playerstoinclude Playerstoinclude { get; init; } = Playerstoinclude.All;

    /// <summary>
    /// Only returns player statistics that have changed in the last X minutes.  You specify how many minutes in time to go back.  Valid entries are:&lt;br&gt;&lt;code&gt;1&lt;/code&gt;,
    ///  &lt;code&gt;2&lt;/code&gt;, etc.
    /// </summary>
    public required string Minutes { get; init; }
}
