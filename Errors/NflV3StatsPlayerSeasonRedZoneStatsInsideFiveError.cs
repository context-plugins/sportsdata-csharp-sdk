using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerSeasonRedZoneStatsInsideFiveErrorResponse : IErrorResponse<NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError>
{
    public static NflV3StatsPlayerSeasonRedZoneStatsInsideFiveErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerSeasonRedZoneStatsInsideFiveErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError.Create(response, ct);
}
