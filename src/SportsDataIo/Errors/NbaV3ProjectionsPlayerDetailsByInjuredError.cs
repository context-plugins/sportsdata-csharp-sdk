using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ProjectionsPlayerDetailsByInjuredError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ProjectionsPlayerDetailsByInjuredError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ProjectionsPlayerDetailsByInjuredError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ProjectionsPlayerDetailsByInjuredError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    private static Task<NbaV3ProjectionsPlayerDetailsByInjuredError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<NbaV3ProjectionsPlayerDetailsByInjuredError> Response { get; } = new(Create);
}
