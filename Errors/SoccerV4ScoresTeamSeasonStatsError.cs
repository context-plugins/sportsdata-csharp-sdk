using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresTeamSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresTeamSeasonStatsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresTeamSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresTeamSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresTeamSeasonStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresTeamSeasonStatsErrorResponse : IErrorResponse<SoccerV4ScoresTeamSeasonStatsError>
{
    public static SoccerV4ScoresTeamSeasonStatsErrorResponse Instance { get; } = new();

    private SoccerV4ScoresTeamSeasonStatsErrorResponse()
    {
    }

    public Task<SoccerV4ScoresTeamSeasonStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4ScoresTeamSeasonStatsError.Create(response, ct);
}
