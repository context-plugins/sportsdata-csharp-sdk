using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ProjectionsProjectedPlayerSeasonStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ProjectionsProjectedPlayerSeasonStatsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ProjectionsProjectedPlayerSeasonStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ProjectionsProjectedPlayerSeasonStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ProjectionsProjectedPlayerSeasonStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ProjectionsProjectedPlayerSeasonStatsErrorResponse : IErrorResponse<NbaV3ProjectionsProjectedPlayerSeasonStatsError>
{
    public static NbaV3ProjectionsProjectedPlayerSeasonStatsErrorResponse Instance { get; } = new();

    private NbaV3ProjectionsProjectedPlayerSeasonStatsErrorResponse()
    {
    }

    public Task<NbaV3ProjectionsProjectedPlayerSeasonStatsError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3ProjectionsProjectedPlayerSeasonStatsError.Create(response, ct);
}
