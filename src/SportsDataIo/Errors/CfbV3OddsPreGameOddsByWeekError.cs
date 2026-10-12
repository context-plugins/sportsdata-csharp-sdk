using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsPreGameOddsByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsPreGameOddsByWeekError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsPreGameOddsByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsPreGameOddsByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<CfbV3OddsPreGameOddsByWeekError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CfbV3OddsPreGameOddsByWeekError> Response { get; } = new(Create);
}
