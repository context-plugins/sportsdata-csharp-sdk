using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresGamesBasicByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresGamesBasicByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresGamesBasicByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresGamesBasicByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresGamesBasicByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresGamesBasicByDateLiveFinalErrorResponse : IErrorResponse<SoccerV4ScoresGamesBasicByDateLiveFinalError>
{
    public static SoccerV4ScoresGamesBasicByDateLiveFinalErrorResponse Instance { get; } = new();

    private SoccerV4ScoresGamesBasicByDateLiveFinalErrorResponse()
    {
    }

    public Task<SoccerV4ScoresGamesBasicByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ScoresGamesBasicByDateLiveFinalError.Create(response, ct);
}
