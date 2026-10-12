using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.MmaV3Odds;

/// <summary>
/// The inputs of the MmaV3OddsBettingEventsByEvent operation.
/// </summary>
public sealed record MmaV3OddsBettingEventsByEventRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The top level EventId for the event (i.e. UFC 250).  Distinct from the BettingEventId.
    /// </summary>
    public required string EventId { get; init; }
}
