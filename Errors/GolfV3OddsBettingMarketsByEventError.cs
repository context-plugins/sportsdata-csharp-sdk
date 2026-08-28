using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsData.Core.ErrorResponse;
using SportsData.Core.Models;
using SportsData.Models;

namespace SportsData.Errors;

public sealed class GolfV3OddsBettingMarketsByEventError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsBettingMarketsByEventError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsBettingMarketsByEventError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsBettingMarketsByEventError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsBettingMarketsByEventError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsBettingMarketsByEventErrorResponse : IErrorResponse<GolfV3OddsBettingMarketsByEventError>
{
    public static GolfV3OddsBettingMarketsByEventErrorResponse Instance { get; } = new();

    private GolfV3OddsBettingMarketsByEventErrorResponse()
    {
    }

    public Task<GolfV3OddsBettingMarketsByEventError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV3OddsBettingMarketsByEventError.Create(response, ct);
}
