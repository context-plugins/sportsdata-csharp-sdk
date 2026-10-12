using SportsDataIo.Models.Enums;

namespace SportsDataIo.Requests.NascarV2;

/// <summary>
/// The inputs of the NascarV2FantasygamestatsbyraceFantasyPointsByRace operation.
/// </summary>
public sealed record NascarV2FantasygamestatsbyraceFantasyPointsByRaceRequest
{
    /// <summary>
    /// Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.
    /// </summary>
    public Format Format { get; init; } = Format.Json;

    /// <summary>
    /// Unique FantasyData Race ID.
    /// Example:&lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.
    /// </summary>
    public required string Raceid { get; init; }
}
