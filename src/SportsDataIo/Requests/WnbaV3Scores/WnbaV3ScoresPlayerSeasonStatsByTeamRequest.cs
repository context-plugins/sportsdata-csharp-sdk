using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.WnbaV3Scores;

/// <summary>
/// The inputs of the WnbaV3ScoresPlayerSeasonStatsByTeam operation.
/// </summary>
public sealed record WnbaV3ScoresPlayerSeasonStatsByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    public required string Season { get; init; }

    public required string Team { get; init; }
}
