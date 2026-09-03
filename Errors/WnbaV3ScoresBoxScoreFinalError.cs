using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresBoxScoreFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresBoxScoreFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresBoxScoreFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresBoxScoreFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresBoxScoreFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresBoxScoreFinalErrorResponse : IErrorResponse<WnbaV3ScoresBoxScoreFinalError>
{
    public static WnbaV3ScoresBoxScoreFinalErrorResponse Instance { get; } = new();

    private WnbaV3ScoresBoxScoreFinalErrorResponse()
    {
    }

    public Task<WnbaV3ScoresBoxScoreFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresBoxScoreFinalError.Create(response, ct);
}
