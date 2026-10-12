using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2PlayerseasonstatsPlayerSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2PlayerseasonstatsPlayerSeasonStatsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2PlayerseasonstatsPlayerSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2PlayerseasonstatsPlayerSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<GolfV2PlayerseasonstatsPlayerSeasonStatsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GolfV2PlayerseasonstatsPlayerSeasonStatsError> Response { get; } = new(Create);
}
