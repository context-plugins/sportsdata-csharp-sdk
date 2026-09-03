using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresCompetitionsLeaguesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresCompetitionsLeaguesError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresCompetitionsLeaguesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresCompetitionsLeaguesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresCompetitionsLeaguesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresCompetitionsLeaguesErrorResponse : IErrorResponse<SoccerV4ScoresCompetitionsLeaguesError>
{
    public static SoccerV4ScoresCompetitionsLeaguesErrorResponse Instance { get; } = new();

    private SoccerV4ScoresCompetitionsLeaguesErrorResponse()
    {
    }

    public Task<SoccerV4ScoresCompetitionsLeaguesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4ScoresCompetitionsLeaguesError.Create(response, ct);
}
