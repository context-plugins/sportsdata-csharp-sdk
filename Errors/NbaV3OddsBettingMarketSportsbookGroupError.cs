using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingMarketSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingMarketSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingMarketSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingMarketSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsBettingMarketSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsBettingMarketSportsbookGroupErrorResponse : IErrorResponse<NbaV3OddsBettingMarketSportsbookGroupError>
{
    public static NbaV3OddsBettingMarketSportsbookGroupErrorResponse Instance { get; } = new();

    private NbaV3OddsBettingMarketSportsbookGroupErrorResponse()
    {
    }

    public Task<NbaV3OddsBettingMarketSportsbookGroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3OddsBettingMarketSportsbookGroupError.Create(response, ct);
}
