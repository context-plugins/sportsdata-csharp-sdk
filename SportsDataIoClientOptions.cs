using System.Collections.Generic;
using SportsDataIo.Core.Configuration;
using SportsDataIo.Core.Hooks;
using SportsDataIo.Servers;

namespace SportsDataIo;

public class SportsDataIoClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    public string? ApiKeyHeader { get; set; }
    public string? ApiKeyQuery { get; set; }
}
