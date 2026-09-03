using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBettingEventsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBettingEventsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBettingEventsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBettingEventsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresBettingEventsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresBettingEventsBySeasonErrorResponse : IErrorResponse<WnbaV3ScoresBettingEventsBySeasonError>
{
    public static WnbaV3ScoresBettingEventsBySeasonErrorResponse Instance { get; } = new();

    private WnbaV3ScoresBettingEventsBySeasonErrorResponse()
    {
    }

    public Task<WnbaV3ScoresBettingEventsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresBettingEventsBySeasonError.Create(response, ct);
}
