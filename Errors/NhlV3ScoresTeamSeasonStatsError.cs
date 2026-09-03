using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresTeamSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresTeamSeasonStatsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresTeamSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresTeamSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresTeamSeasonStatsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresTeamSeasonStatsErrorResponse : IErrorResponse<NhlV3ScoresTeamSeasonStatsError>
{
    public static NhlV3ScoresTeamSeasonStatsErrorResponse Instance { get; } = new();

    private NhlV3ScoresTeamSeasonStatsErrorResponse()
    {
    }

    public Task<NhlV3ScoresTeamSeasonStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresTeamSeasonStatsError.Create(response, ct);
}
