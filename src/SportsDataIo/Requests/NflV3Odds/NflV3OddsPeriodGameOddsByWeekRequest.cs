using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Odds;

/// <summary>
/// The inputs of the NflV3OddsPeriodGameOddsByWeek operation.
/// </summary>
public sealed record NflV3OddsPeriodGameOddsByWeekRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season, with optional season type. &lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, etc.
    /// </summary>
    public required string Season { get; init; }

    /// <summary>
    /// The week of the scores (games). &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.
    /// </summary>
    public required string Week { get; init; }
}
