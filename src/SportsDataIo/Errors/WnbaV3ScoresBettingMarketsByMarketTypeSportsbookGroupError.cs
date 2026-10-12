using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError> Response { get; } = new(
        Create);
}
