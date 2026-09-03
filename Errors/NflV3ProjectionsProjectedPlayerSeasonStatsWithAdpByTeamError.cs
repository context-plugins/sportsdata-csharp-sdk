using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamErrorResponse : IErrorResponse<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError>
{
    public static NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamErrorResponse Instance { get; } = new();

    private NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamErrorResponse()
    {
    }

    public Task<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError.Create(response, ct);
}
