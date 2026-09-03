using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpErrorResponse : IErrorResponse<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>
{
    public static NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpErrorResponse Instance { get; } = new();

    private NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpErrorResponse()
    {
    }

    public Task<NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.Create(response, ct);
}
