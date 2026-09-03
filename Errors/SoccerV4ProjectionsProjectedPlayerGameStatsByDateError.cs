using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ProjectionsProjectedPlayerGameStatsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ProjectionsProjectedPlayerGameStatsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ProjectionsProjectedPlayerGameStatsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ProjectionsProjectedPlayerGameStatsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ProjectionsProjectedPlayerGameStatsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ProjectionsProjectedPlayerGameStatsByDateErrorResponse : IErrorResponse<SoccerV4ProjectionsProjectedPlayerGameStatsByDateError>
{
    public static SoccerV4ProjectionsProjectedPlayerGameStatsByDateErrorResponse Instance { get; } = new();

    private SoccerV4ProjectionsProjectedPlayerGameStatsByDateErrorResponse()
    {
    }

    public Task<SoccerV4ProjectionsProjectedPlayerGameStatsByDateError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ProjectionsProjectedPlayerGameStatsByDateError.Create(response, ct);
}
