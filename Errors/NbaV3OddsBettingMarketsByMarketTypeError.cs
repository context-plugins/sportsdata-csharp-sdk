using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingMarketsByMarketTypeError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingMarketsByMarketTypeError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingMarketsByMarketTypeError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingMarketsByMarketTypeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsBettingMarketsByMarketTypeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsBettingMarketsByMarketTypeErrorResponse : IErrorResponse<NbaV3OddsBettingMarketsByMarketTypeError>
{
    public static NbaV3OddsBettingMarketsByMarketTypeErrorResponse Instance { get; } = new();

    private NbaV3OddsBettingMarketsByMarketTypeErrorResponse()
    {
    }

    public Task<NbaV3OddsBettingMarketsByMarketTypeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3OddsBettingMarketsByMarketTypeError.Create(response, ct);
}
