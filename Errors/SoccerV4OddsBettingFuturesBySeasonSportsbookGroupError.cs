using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsBettingFuturesBySeasonSportsbookGroupErrorResponse : IErrorResponse<SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError>
{
    public static SoccerV4OddsBettingFuturesBySeasonSportsbookGroupErrorResponse Instance { get; } = new();

    private SoccerV4OddsBettingFuturesBySeasonSportsbookGroupErrorResponse()
    {
    }

    public Task<SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4OddsBettingFuturesBySeasonSportsbookGroupError.Create(response, ct);
}
