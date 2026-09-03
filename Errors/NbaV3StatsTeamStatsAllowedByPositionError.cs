using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsTeamStatsAllowedByPositionError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsTeamStatsAllowedByPositionError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsTeamStatsAllowedByPositionError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsTeamStatsAllowedByPositionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsTeamStatsAllowedByPositionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsTeamStatsAllowedByPositionErrorResponse : IErrorResponse<NbaV3StatsTeamStatsAllowedByPositionError>
{
    public static NbaV3StatsTeamStatsAllowedByPositionErrorResponse Instance { get; } = new();

    private NbaV3StatsTeamStatsAllowedByPositionErrorResponse()
    {
    }

    public Task<NbaV3StatsTeamStatsAllowedByPositionError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3StatsTeamStatsAllowedByPositionError.Create(response, ct);
}
