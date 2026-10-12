using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MmaV3Odds;

/// <summary>
/// The inputs of the MmaV3OddsEventFightOddsLineMovement operation.
/// </summary>
public sealed record MmaV3OddsEventFightOddsLineMovementRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The unique ID of this event. &lt;br&gt; Examples: &lt;code&gt;51&lt;/code&gt;, &lt;code&gt;52&lt;/code&gt;, etc.
    /// </summary>
    public required string Eventid { get; init; }
}
