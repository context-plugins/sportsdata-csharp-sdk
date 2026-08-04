using Sportsdata.Core.Authentication;
using Sportsdata.Core.Authentication.ApiKey;

namespace Sportsdata;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyHeader { get; }
    public IAuthScheme ApiKeyQuery { get; }

    public AuthSchemes(SportsdataClientOptions options)
    {
        ApiKeyHeader = ApiKeyHeaderScheme.Create("Ocp-Apim-Subscription-Key", options.ApiKeyHeader);
        ApiKeyQuery = ApiKeyQueryScheme.Create("key", options.ApiKeyQuery);
    }
}
