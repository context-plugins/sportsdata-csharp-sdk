using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse : IErrorResponse<CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>
{
    public static CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse Instance { get; } = new();

    private CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse()
    {
    }

    public Task<CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Create(response, ct);
}
