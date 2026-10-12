using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CfbV3Scores;

/// <summary>
/// The inputs of the CfbV3ScoresTeamGameStatsByWeekLiveFinal operation.
/// </summary>
public sealed record CfbV3ScoresTeamGameStatsByWeekLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season.
    ///           &lt;br&gt;Examples: &lt;code&gt;2015&lt;/code&gt;, &lt;code&gt;2016&lt;/code&gt;, etc.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// The week of the game(s).
    ///           &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, &lt;code&gt;3&lt;/code&gt;, etc.
    /// </summary>
    public required string Week { get; init; }
}
