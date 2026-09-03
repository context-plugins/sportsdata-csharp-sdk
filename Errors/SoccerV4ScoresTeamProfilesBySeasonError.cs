using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresTeamProfilesBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresTeamProfilesBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresTeamProfilesBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresTeamProfilesBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresTeamProfilesBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresTeamProfilesBySeasonErrorResponse : IErrorResponse<SoccerV4ScoresTeamProfilesBySeasonError>
{
    public static SoccerV4ScoresTeamProfilesBySeasonErrorResponse Instance { get; } = new();

    private SoccerV4ScoresTeamProfilesBySeasonErrorResponse()
    {
    }

    public Task<SoccerV4ScoresTeamProfilesBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4ScoresTeamProfilesBySeasonError.Create(response, ct);
}
