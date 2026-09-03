using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerGameRedZoneStatsInsideTenError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerGameRedZoneStatsInsideTenError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerGameRedZoneStatsInsideTenError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerGameRedZoneStatsInsideTenError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerGameRedZoneStatsInsideTenError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerGameRedZoneStatsInsideTenErrorResponse : IErrorResponse<NflV3StatsPlayerGameRedZoneStatsInsideTenError>
{
    public static NflV3StatsPlayerGameRedZoneStatsInsideTenErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerGameRedZoneStatsInsideTenErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerGameRedZoneStatsInsideTenError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3StatsPlayerGameRedZoneStatsInsideTenError.Create(response, ct);
}
