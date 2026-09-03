using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerSeasonThirdDownStatsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerSeasonThirdDownStatsError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerSeasonThirdDownStatsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerSeasonThirdDownStatsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerSeasonThirdDownStatsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerSeasonThirdDownStatsErrorResponse : IErrorResponse<NflV3StatsPlayerSeasonThirdDownStatsError>
{
    public static NflV3StatsPlayerSeasonThirdDownStatsErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerSeasonThirdDownStatsErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerSeasonThirdDownStatsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsPlayerSeasonThirdDownStatsError.Create(response, ct);
}
