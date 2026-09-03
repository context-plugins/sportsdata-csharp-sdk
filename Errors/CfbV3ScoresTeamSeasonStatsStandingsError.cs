using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresTeamSeasonStatsStandingsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresTeamSeasonStatsStandingsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresTeamSeasonStatsStandingsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresTeamSeasonStatsStandingsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresTeamSeasonStatsStandingsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresTeamSeasonStatsStandingsErrorResponse : IErrorResponse<CfbV3ScoresTeamSeasonStatsStandingsError>
{
    public static CfbV3ScoresTeamSeasonStatsStandingsErrorResponse Instance { get; } = new();

    private CfbV3ScoresTeamSeasonStatsStandingsErrorResponse()
    {
    }

    public Task<CfbV3ScoresTeamSeasonStatsStandingsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3ScoresTeamSeasonStatsStandingsError.Create(response, ct);
}
