using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ProjectionsProjectedPlayerGameStatsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ProjectionsProjectedPlayerGameStatsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ProjectionsProjectedPlayerGameStatsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ProjectionsProjectedPlayerGameStatsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<NbaV3ProjectionsProjectedPlayerGameStatsByDateError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<NbaV3ProjectionsProjectedPlayerGameStatsByDateError> Response { get; } = new(
        Create);
}
