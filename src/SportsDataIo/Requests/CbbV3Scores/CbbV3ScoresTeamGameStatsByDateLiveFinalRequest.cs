using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.CbbV3Scores;

/// <summary>
/// The inputs of the CbbV3ScoresTeamGameStatsByDateLiveFinal operation.
/// </summary>
public sealed record CbbV3ScoresTeamGameStatsByDateLiveFinalRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The date of the game(s).
    /// &lt;br&gt;Examples: &lt;code&gt;2018-FEB-27&lt;/code&gt;, &lt;code&gt;2017-DEC-01&lt;/code&gt;.
    /// </summary>
    public required string Date { get; init; }
}
