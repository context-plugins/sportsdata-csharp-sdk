using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Scores;

/// <summary>
/// The inputs of the NflV3ScoresPlayerGameLogsBySeason operation.
/// </summary>
public sealed record NflV3ScoresPlayerGameLogsBySeasonRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Season to get games from. Example &lt;code&gt;2019POST&lt;/code&gt;, &lt;code&gt;2020&lt;/code&gt;
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// Unique ID of team.  Example &lt;code&gt; 8 &lt;/code&gt;
    /// </summary>
    public required string Teamid { get; init; }

    /// <summary>
    /// How many games to return. Example &lt;code&gt;all&lt;/code&gt;, &lt;code&gt;10&lt;/code&gt;, &lt;code&gt;25&lt;/code&gt;
    /// </summary>
    public required string Numberofgames { get; init; }
}
