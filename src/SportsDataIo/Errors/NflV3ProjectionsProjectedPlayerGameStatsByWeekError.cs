using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ProjectionsProjectedPlayerGameStatsByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsProjectedPlayerGameStatsByWeekError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsProjectedPlayerGameStatsByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsProjectedPlayerGameStatsByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<NflV3ProjectionsProjectedPlayerGameStatsByWeekError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<NflV3ProjectionsProjectedPlayerGameStatsByWeekError> Response { get; } = new(
        Create);
}
