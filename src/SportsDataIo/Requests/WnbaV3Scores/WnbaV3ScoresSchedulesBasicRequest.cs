using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresSchedulesBasic operation.
/// </summary>
public sealed record WnbaV3ScoresSchedulesBasicRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2019&lt;/code&gt;, &lt;code&gt;2019PRE&lt;/code&gt;, &lt;code&gt;2019POST&lt;/code&gt;, &lt;code&gt;2019REG&lt;/code&gt;, etc.
    /// </summary>
    public required string Season { get; init; }
}
