using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresTeamSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresTeamSeasonStatsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresTeamSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresTeamSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresTeamSeasonStatsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresTeamSeasonStatsErrorResponse : IErrorResponse<MlbV3ScoresTeamSeasonStatsError>
{
    public static MlbV3ScoresTeamSeasonStatsErrorResponse Instance { get; } = new();

    private MlbV3ScoresTeamSeasonStatsErrorResponse()
    {
    }

    public Task<MlbV3ScoresTeamSeasonStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresTeamSeasonStatsError.Create(response, ct);
}
