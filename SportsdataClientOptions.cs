using Sportsdata.Core.Configuration;
using Sportsdata.Servers;

namespace Sportsdata;

public class SportsdataClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    public string? ApiKeyHeader { get; set; }
    public string? ApiKeyQuery { get; set; }
}
