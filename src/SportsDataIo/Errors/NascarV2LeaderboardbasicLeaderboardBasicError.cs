using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2LeaderboardbasicLeaderboardBasicError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2LeaderboardbasicLeaderboardBasicError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2LeaderboardbasicLeaderboardBasicError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2LeaderboardbasicLeaderboardBasicError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<NascarV2LeaderboardbasicLeaderboardBasicError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<NascarV2LeaderboardbasicLeaderboardBasicError> Response { get; } = new(Create);
}
