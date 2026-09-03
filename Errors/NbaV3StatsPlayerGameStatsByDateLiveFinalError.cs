using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsPlayerGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsPlayerGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsPlayerGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsPlayerGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsPlayerGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsPlayerGameStatsByDateLiveFinalErrorResponse : IErrorResponse<NbaV3StatsPlayerGameStatsByDateLiveFinalError>
{
    public static NbaV3StatsPlayerGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private NbaV3StatsPlayerGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<NbaV3StatsPlayerGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3StatsPlayerGameStatsByDateLiveFinalError.Create(response, ct);
}
