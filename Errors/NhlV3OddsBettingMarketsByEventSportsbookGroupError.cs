using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsBettingMarketsByEventSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsBettingMarketsByEventSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsBettingMarketsByEventSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsBettingMarketsByEventSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsBettingMarketsByEventSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsBettingMarketsByEventSportsbookGroupErrorResponse : IErrorResponse<NhlV3OddsBettingMarketsByEventSportsbookGroupError>
{
    public static NhlV3OddsBettingMarketsByEventSportsbookGroupErrorResponse Instance { get; } = new();

    private NhlV3OddsBettingMarketsByEventSportsbookGroupErrorResponse()
    {
    }

    public Task<NhlV3OddsBettingMarketsByEventSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => NhlV3OddsBettingMarketsByEventSportsbookGroupError.Create(response, ct);
}
