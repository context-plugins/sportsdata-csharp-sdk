using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Scores;

/// <summary>
/// The inputs of the NflV3ScoresGamesBySeasonLiveFinal operation.
/// </summary>
public sealed record NflV3ScoresGamesBySeasonLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018PRE&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, &lt;code&gt;2018STAR&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.
    /// </summary>
    public required string Season { get; init; }
}
