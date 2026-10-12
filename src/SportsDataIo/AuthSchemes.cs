using SportsDataIo.Core.Authentication;
using SportsDataIo.Core.Authentication.ApiKey;

namespace SportsDataIo;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyHeader { get; }
    public IAuthScheme ApiKeyQuery { get; }

    public AuthSchemes(SportsDataIoClientOptions options)
    {
        ApiKeyHeader = ApiKeyHeaderScheme.Create("Ocp-Apim-Subscription-Key", options.ApiKeyHeader);
        ApiKeyQuery = ApiKeyQueryScheme.Create("key", options.ApiKeyQuery);
    }
}
