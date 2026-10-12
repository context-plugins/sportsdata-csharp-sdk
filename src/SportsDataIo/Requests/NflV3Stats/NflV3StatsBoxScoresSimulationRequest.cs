using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Stats;

/// <summary>
/// The inputs of the NflV3StatsBoxScoresSimulation operation.
/// </summary>
public sealed record NflV3StatsBoxScoresSimulationRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The number of plays to progress in this NFL live game simulation. Example entries are &lt;code&gt;0&lt;/code&gt;, &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, &lt;code&gt;3&lt;/code&gt;, &lt;code&gt;150&lt;/code&gt;, &lt;code&gt;200&lt;/code&gt;, etc.
    /// </summary>
    public required string Numberofplays { get; init; }
}
