using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.GolfV2;

/// <summary>
/// The inputs of the GolfV2PlayerPlayer operation.
/// </summary>
public sealed record GolfV2PlayerPlayerRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Unique FantasyData Player ID.
    /// Example:&lt;code&gt;40000019&lt;/code&gt;.
    /// </summary>
    public required string Playerid { get; init; }
}
