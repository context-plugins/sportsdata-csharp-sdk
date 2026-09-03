using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsBettingMarketsByMarketTypeError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsBettingMarketsByMarketTypeError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsBettingMarketsByMarketTypeError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsBettingMarketsByMarketTypeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsBettingMarketsByMarketTypeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsBettingMarketsByMarketTypeErrorResponse : IErrorResponse<NflV3OddsBettingMarketsByMarketTypeError>
{
    public static NflV3OddsBettingMarketsByMarketTypeErrorResponse Instance { get; } = new();

    private NflV3OddsBettingMarketsByMarketTypeErrorResponse()
    {
    }

    public Task<NflV3OddsBettingMarketsByMarketTypeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3OddsBettingMarketsByMarketTypeError.Create(response, ct);
}
