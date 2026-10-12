using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MlbV3Scores;

/// <summary>
/// The inputs of the MlbV3ScoresTeamSeasonStats operation.
/// </summary>
public sealed record MlbV3ScoresTeamSeasonStatsRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season.
    /// &lt;br&gt;Examples: &lt;code&gt;2017&lt;/code&gt;, &lt;code&gt;2018&lt;/code&gt;.
    /// </summary>
    public required string Season { get; init; }
}
