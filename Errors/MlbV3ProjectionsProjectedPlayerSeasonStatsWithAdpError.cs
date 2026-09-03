using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpErrorResponse : IErrorResponse<MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>
{
    public static MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpErrorResponse Instance { get; } = new();

    private MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpErrorResponse()
    {
    }

    public Task<MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError> Map(HttpResponseMessage response,
        CancellationToken ct) => MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.Create(response, ct);
}
