using SportsDataIo.Core;
using SportsDataIo.Core.Authentication;
using SportsDataIo.Core.Authentication.ApiKey;

namespace SportsDataIo;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKeyHeader { get; }
    public IAuthScheme ApiKeyQuery { get; }

    public AuthSchemes(SportsDataIoClientOptions options)
    {
        ApiKeyHeader =
            ApiKeyHeaderScheme.Create(
                "ApiKeyHeader",
                "Ocp-Apim-Subscription-Key",
                options.ApiKeyHeaderProvider,
                options.ApiKeyHeader ?? EnvironmentVariables.Get("SPORTS_DATA_IO_API_KEY_HEADER"));
        ApiKeyQuery =
            ApiKeyQueryScheme.Create(
                "ApiKeyQuery",
                "key",
                options.ApiKeyQueryProvider,
                options.ApiKeyQuery ?? EnvironmentVariables.Get("SPORTS_DATA_IO_API_KEY_QUERY"));
    }
}
