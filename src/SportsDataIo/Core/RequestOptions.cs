using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using SportsDataIo.Core.Hooks;

namespace SportsDataIo.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
