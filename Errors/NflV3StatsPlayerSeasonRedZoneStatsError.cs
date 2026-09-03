using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerSeasonRedZoneStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerSeasonRedZoneStatsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerSeasonRedZoneStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerSeasonRedZoneStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerSeasonRedZoneStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerSeasonRedZoneStatsErrorResponse : IErrorResponse<NflV3StatsPlayerSeasonRedZoneStatsError>
{
    public static NflV3StatsPlayerSeasonRedZoneStatsErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerSeasonRedZoneStatsErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerSeasonRedZoneStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsPlayerSeasonRedZoneStatsError.Create(response, ct);
}
