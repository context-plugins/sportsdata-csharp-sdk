using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerSeasonRedZoneStatsInsideTenError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerSeasonRedZoneStatsInsideTenError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerSeasonRedZoneStatsInsideTenError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerSeasonRedZoneStatsInsideTenError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerSeasonRedZoneStatsInsideTenError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerSeasonRedZoneStatsInsideTenErrorResponse : IErrorResponse<NflV3StatsPlayerSeasonRedZoneStatsInsideTenError>
{
    public static NflV3StatsPlayerSeasonRedZoneStatsInsideTenErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerSeasonRedZoneStatsInsideTenErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerSeasonRedZoneStatsInsideTenError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3StatsPlayerSeasonRedZoneStatsInsideTenError.Create(response, ct);
}
