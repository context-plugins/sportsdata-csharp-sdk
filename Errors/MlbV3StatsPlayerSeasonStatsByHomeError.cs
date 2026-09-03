using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsPlayerSeasonStatsByHomeError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsPlayerSeasonStatsByHomeError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsPlayerSeasonStatsByHomeError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsPlayerSeasonStatsByHomeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsPlayerSeasonStatsByHomeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsPlayerSeasonStatsByHomeErrorResponse : IErrorResponse<MlbV3StatsPlayerSeasonStatsByHomeError>
{
    public static MlbV3StatsPlayerSeasonStatsByHomeErrorResponse Instance { get; } = new();

    private MlbV3StatsPlayerSeasonStatsByHomeErrorResponse()
    {
    }

    public Task<MlbV3StatsPlayerSeasonStatsByHomeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsPlayerSeasonStatsByHomeError.Create(response, ct);
}
