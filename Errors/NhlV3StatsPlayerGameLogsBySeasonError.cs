using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3StatsPlayerGameLogsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3StatsPlayerGameLogsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3StatsPlayerGameLogsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3StatsPlayerGameLogsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3StatsPlayerGameLogsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3StatsPlayerGameLogsBySeasonErrorResponse : IErrorResponse<NhlV3StatsPlayerGameLogsBySeasonError>
{
    public static NhlV3StatsPlayerGameLogsBySeasonErrorResponse Instance { get; } = new();

    private NhlV3StatsPlayerGameLogsBySeasonErrorResponse()
    {
    }

    public Task<NhlV3StatsPlayerGameLogsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3StatsPlayerGameLogsBySeasonError.Create(response, ct);
}
