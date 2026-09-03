using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBoxScoresByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBoxScoresByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBoxScoresByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBoxScoresByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresBoxScoresByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresBoxScoresByDateFinalErrorResponse : IErrorResponse<WnbaV3ScoresBoxScoresByDateFinalError>
{
    public static WnbaV3ScoresBoxScoresByDateFinalErrorResponse Instance { get; } = new();

    private WnbaV3ScoresBoxScoresByDateFinalErrorResponse()
    {
    }

    public Task<WnbaV3ScoresBoxScoresByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresBoxScoresByDateFinalError.Create(response, ct);
}
