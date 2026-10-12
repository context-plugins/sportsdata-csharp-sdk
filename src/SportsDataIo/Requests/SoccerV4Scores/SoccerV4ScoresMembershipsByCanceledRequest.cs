using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.SoccerV4Scores;

/// <summary>
/// The inputs of the SoccerV4ScoresMembershipsByCanceled operation.
/// </summary>
public sealed record SoccerV4ScoresMembershipsByCanceledRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
