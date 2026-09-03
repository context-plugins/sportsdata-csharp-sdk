using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingMarketsByEventSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingMarketsByEventSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingMarketsByEventSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingMarketsByEventSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsBettingMarketsByEventSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsBettingMarketsByEventSportsbookGroupErrorResponse : IErrorResponse<NbaV3OddsBettingMarketsByEventSportsbookGroupError>
{
    public static NbaV3OddsBettingMarketsByEventSportsbookGroupErrorResponse Instance { get; } = new();

    private NbaV3OddsBettingMarketsByEventSportsbookGroupErrorResponse()
    {
    }

    public Task<NbaV3OddsBettingMarketsByEventSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3OddsBettingMarketsByEventSportsbookGroupError.Create(response, ct);
}
