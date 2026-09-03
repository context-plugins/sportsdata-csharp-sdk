using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsBettingMarketSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsBettingMarketSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsBettingMarketSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsBettingMarketSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsBettingMarketSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsBettingMarketSportsbookGroupErrorResponse : IErrorResponse<NhlV3OddsBettingMarketSportsbookGroupError>
{
    public static NhlV3OddsBettingMarketSportsbookGroupErrorResponse Instance { get; } = new();

    private NhlV3OddsBettingMarketSportsbookGroupErrorResponse()
    {
    }

    public Task<NhlV3OddsBettingMarketSportsbookGroupError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3OddsBettingMarketSportsbookGroupError.Create(response, ct);
}
