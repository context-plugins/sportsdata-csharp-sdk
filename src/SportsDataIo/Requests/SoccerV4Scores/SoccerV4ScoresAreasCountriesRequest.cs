using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.SoccerV4Scores;

/// <summary>
/// The inputs of the SoccerV4ScoresAreasCountries operation.
/// </summary>
public sealed record SoccerV4ScoresAreasCountriesRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;
}
