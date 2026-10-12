using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3HeadshotsHeadshotsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3HeadshotsHeadshotsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3HeadshotsHeadshotsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3HeadshotsHeadshotsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<NhlV3HeadshotsHeadshotsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<NhlV3HeadshotsHeadshotsError> Response { get; } = new(Create);
}
