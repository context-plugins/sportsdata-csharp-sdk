using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse : IErrorResponse<SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError>
{
    public static SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse Instance { get; } = new();

    private SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse()
    {
    }

    public Task<SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        SoccerV4OddsBettingMarketsByMarketTypeSportsbookGroupError.Create(response, ct);
}
