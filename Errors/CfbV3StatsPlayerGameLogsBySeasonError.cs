using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3StatsPlayerGameLogsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3StatsPlayerGameLogsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3StatsPlayerGameLogsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3StatsPlayerGameLogsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3StatsPlayerGameLogsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3StatsPlayerGameLogsBySeasonErrorResponse : IErrorResponse<CfbV3StatsPlayerGameLogsBySeasonError>
{
    public static CfbV3StatsPlayerGameLogsBySeasonErrorResponse Instance { get; } = new();

    private CfbV3StatsPlayerGameLogsBySeasonErrorResponse()
    {
    }

    public Task<CfbV3StatsPlayerGameLogsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3StatsPlayerGameLogsBySeasonError.Create(response, ct);
}
