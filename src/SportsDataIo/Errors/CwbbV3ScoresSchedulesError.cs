using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CwbbV3ScoresSchedulesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CwbbV3ScoresSchedulesError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CwbbV3ScoresSchedulesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CwbbV3ScoresSchedulesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<CwbbV3ScoresSchedulesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CwbbV3ScoresSchedulesError> Response { get; } = new(Create);
}
