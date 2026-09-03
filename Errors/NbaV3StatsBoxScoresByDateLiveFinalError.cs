using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsBoxScoresByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsBoxScoresByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsBoxScoresByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsBoxScoresByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsBoxScoresByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsBoxScoresByDateLiveFinalErrorResponse : IErrorResponse<NbaV3StatsBoxScoresByDateLiveFinalError>
{
    public static NbaV3StatsBoxScoresByDateLiveFinalErrorResponse Instance { get; } = new();

    private NbaV3StatsBoxScoresByDateLiveFinalErrorResponse()
    {
    }

    public Task<NbaV3StatsBoxScoresByDateLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3StatsBoxScoresByDateLiveFinalError.Create(response, ct);
}
