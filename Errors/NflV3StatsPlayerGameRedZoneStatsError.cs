using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerGameRedZoneStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerGameRedZoneStatsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerGameRedZoneStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerGameRedZoneStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerGameRedZoneStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerGameRedZoneStatsErrorResponse : IErrorResponse<NflV3StatsPlayerGameRedZoneStatsError>
{
    public static NflV3StatsPlayerGameRedZoneStatsErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerGameRedZoneStatsErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerGameRedZoneStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsPlayerGameRedZoneStatsError.Create(response, ct);
}
