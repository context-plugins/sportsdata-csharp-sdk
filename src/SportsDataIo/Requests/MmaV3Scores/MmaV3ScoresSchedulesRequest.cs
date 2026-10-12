using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MmaV3Scores;

/// <summary>
/// The inputs of the MmaV3ScoresSchedules operation.
/// </summary>
public sealed record MmaV3ScoresSchedulesRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The name of the league.&lt;br&gt;Examples: &lt;code&gt;UFC&lt;/code&gt;, etc
    /// </summary>
    public required string League { get; init; }

    /// <summary>
    /// Year of the season.&lt;br&gt;Examples: &lt;code&gt;2019&lt;/code&gt;, &lt;code&gt;2020&lt;/code&gt;, etc.
    /// </summary>
    public required string Season { get; init; }
}
