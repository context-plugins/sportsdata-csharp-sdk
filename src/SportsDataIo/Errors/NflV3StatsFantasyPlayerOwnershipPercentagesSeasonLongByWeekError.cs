using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError> Response { get; } = new(
        Create);
}
