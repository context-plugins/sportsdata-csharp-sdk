using System.Collections.Generic;
using SportsData.Core.Configuration;
using SportsData.Core.Hooks;
using SportsData.Servers;

namespace SportsData;

public class SportsDataClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    public string? ApiKeyHeader { get; set; }
    public string? ApiKeyQuery { get; set; }
}
