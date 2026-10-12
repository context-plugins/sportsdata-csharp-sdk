using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3RotoBallerPremiumNews;

/// <summary>
/// The inputs of the NflV3NewsRotoballerPremiumNewsByTeam operation.
/// </summary>
public sealed record NflV3NewsRotoballerPremiumNewsByTeamRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Abbreviation of the team. Example: &lt;code&gt;WAS&lt;/code&gt;.
    /// </summary>
    public required string Team { get; init; }
}
