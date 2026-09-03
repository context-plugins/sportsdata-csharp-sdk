using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsBettingMarketsByMarketTypeError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsBettingMarketsByMarketTypeError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsBettingMarketsByMarketTypeError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsBettingMarketsByMarketTypeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsBettingMarketsByMarketTypeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsBettingMarketsByMarketTypeErrorResponse : IErrorResponse<SoccerV4OddsBettingMarketsByMarketTypeError>
{
    public static SoccerV4OddsBettingMarketsByMarketTypeErrorResponse Instance { get; } = new();

    private SoccerV4OddsBettingMarketsByMarketTypeErrorResponse()
    {
    }

    public Task<SoccerV4OddsBettingMarketsByMarketTypeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4OddsBettingMarketsByMarketTypeError.Create(response, ct);
}
