using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3ScoresFighterProfilesBasicAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3ScoresFighterProfilesBasicAllError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3ScoresFighterProfilesBasicAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3ScoresFighterProfilesBasicAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<MmaV3ScoresFighterProfilesBasicAllError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MmaV3ScoresFighterProfilesBasicAllError> Response { get; } = new(Create);
}
