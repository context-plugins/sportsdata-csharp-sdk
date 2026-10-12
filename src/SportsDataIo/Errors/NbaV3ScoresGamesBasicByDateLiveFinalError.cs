using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresGamesBasicByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresGamesBasicByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresGamesBasicByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresGamesBasicByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<NbaV3ScoresGamesBasicByDateLiveFinalError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<NbaV3ScoresGamesBasicByDateLiveFinalError> Response { get; } = new(Create);
}
