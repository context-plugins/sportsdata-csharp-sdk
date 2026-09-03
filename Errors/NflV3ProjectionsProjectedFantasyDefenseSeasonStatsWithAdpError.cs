using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpErrorResponse : IErrorResponse<NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError>
{
    public static NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpErrorResponse Instance { get; } = new();

    private NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpErrorResponse()
    {
    }

    public Task<NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError.Create(response, ct);
}
