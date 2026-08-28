using SportsData.Core.Authentication;
using SportsData.Core.Authentication.ApiKey;

namespace SportsData;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyHeader { get; }
    public IAuthScheme ApiKeyQuery { get; }

    public AuthSchemes(SportsDataClientOptions options)
    {
        ApiKeyHeader = ApiKeyHeaderScheme.Create("Ocp-Apim-Subscription-Key", options.ApiKeyHeader);
        ApiKeyQuery = ApiKeyQueryScheme.Create("key", options.ApiKeyQuery);
    }
}
