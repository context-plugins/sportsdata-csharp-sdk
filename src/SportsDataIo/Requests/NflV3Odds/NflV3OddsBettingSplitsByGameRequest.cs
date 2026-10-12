using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NflV3Odds;

/// <summary>
/// The inputs of the NflV3OddsBettingSplitsByGame operation.
/// </summary>
public sealed record NflV3OddsBettingSplitsByGameRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// The ScoreID of the desired game to get Betting Market Splits for
    /// </summary>
    public required string ScoreId { get; init; }
}
