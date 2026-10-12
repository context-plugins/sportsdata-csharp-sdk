using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError> Response { get; } = new(
        Create);
}
