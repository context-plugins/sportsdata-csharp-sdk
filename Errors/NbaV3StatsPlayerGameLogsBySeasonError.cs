using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsPlayerGameLogsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsPlayerGameLogsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsPlayerGameLogsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsPlayerGameLogsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsPlayerGameLogsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsPlayerGameLogsBySeasonErrorResponse : IErrorResponse<NbaV3StatsPlayerGameLogsBySeasonError>
{
    public static NbaV3StatsPlayerGameLogsBySeasonErrorResponse Instance { get; } = new();

    private NbaV3StatsPlayerGameLogsBySeasonErrorResponse()
    {
    }

    public Task<NbaV3StatsPlayerGameLogsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3StatsPlayerGameLogsBySeasonError.Create(response, ct);
}
