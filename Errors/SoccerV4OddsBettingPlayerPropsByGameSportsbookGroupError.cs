using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse : IErrorResponse<SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError>
{
    public static SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse Instance { get; } = new();

    private SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse()
    {
    }

    public Task<SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4OddsBettingPlayerPropsByGameSportsbookGroupError.Create(response, ct);
}
