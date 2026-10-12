using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingSplitsByBettingMarketError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingSplitsByBettingMarketError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingSplitsByBettingMarketError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingSplitsByBettingMarketError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<NbaV3OddsBettingSplitsByBettingMarketError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<NbaV3OddsBettingSplitsByBettingMarketError> Response { get; } = new(Create);
}
