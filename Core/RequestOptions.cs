using Microsoft.Extensions.Logging;

namespace Sportsdata.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }
}
