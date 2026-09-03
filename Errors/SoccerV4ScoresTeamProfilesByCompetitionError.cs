using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresTeamProfilesByCompetitionError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresTeamProfilesByCompetitionError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresTeamProfilesByCompetitionError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresTeamProfilesByCompetitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresTeamProfilesByCompetitionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresTeamProfilesByCompetitionErrorResponse : IErrorResponse<SoccerV4ScoresTeamProfilesByCompetitionError>
{
    public static SoccerV4ScoresTeamProfilesByCompetitionErrorResponse Instance { get; } = new();

    private SoccerV4ScoresTeamProfilesByCompetitionErrorResponse()
    {
    }

    public Task<SoccerV4ScoresTeamProfilesByCompetitionError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ScoresTeamProfilesByCompetitionError.Create(response, ct);
}
