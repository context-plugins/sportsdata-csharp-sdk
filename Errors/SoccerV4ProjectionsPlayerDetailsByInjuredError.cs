using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ProjectionsPlayerDetailsByInjuredError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ProjectionsPlayerDetailsByInjuredError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ProjectionsPlayerDetailsByInjuredError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ProjectionsPlayerDetailsByInjuredError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ProjectionsPlayerDetailsByInjuredError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ProjectionsPlayerDetailsByInjuredErrorResponse : IErrorResponse<SoccerV4ProjectionsPlayerDetailsByInjuredError>
{
    public static SoccerV4ProjectionsPlayerDetailsByInjuredErrorResponse Instance { get; } = new();

    private SoccerV4ProjectionsPlayerDetailsByInjuredErrorResponse()
    {
    }

    public Task<SoccerV4ProjectionsPlayerDetailsByInjuredError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ProjectionsPlayerDetailsByInjuredError.Create(response, ct);
}
