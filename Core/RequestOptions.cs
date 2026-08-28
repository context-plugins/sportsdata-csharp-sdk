using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using SportsData.Core.Hooks;

namespace SportsData.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
