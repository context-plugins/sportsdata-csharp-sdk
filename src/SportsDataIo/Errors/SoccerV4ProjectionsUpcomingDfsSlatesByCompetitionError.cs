using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError> Response { get; } = new(
        Create);
}
