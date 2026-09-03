using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsBettingResultsByMarketSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsBettingResultsByMarketSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsBettingResultsByMarketSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsBettingResultsByMarketSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsBettingResultsByMarketSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsBettingResultsByMarketSportsbookGroupErrorResponse : IErrorResponse<NhlV3OddsBettingResultsByMarketSportsbookGroupError>
{
    public static NhlV3OddsBettingResultsByMarketSportsbookGroupErrorResponse Instance { get; } = new();

    private NhlV3OddsBettingResultsByMarketSportsbookGroupErrorResponse()
    {
    }

    public Task<NhlV3OddsBettingResultsByMarketSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NhlV3OddsBettingResultsByMarketSportsbookGroupError.Create(response, ct);
}
