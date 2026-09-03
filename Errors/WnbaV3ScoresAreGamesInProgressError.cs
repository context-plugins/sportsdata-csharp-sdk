using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresAreGamesInProgressError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresAreGamesInProgressError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresAreGamesInProgressError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresAreGamesInProgressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresAreGamesInProgressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresAreGamesInProgressErrorResponse : IErrorResponse<WnbaV3ScoresAreGamesInProgressError>
{
    public static WnbaV3ScoresAreGamesInProgressErrorResponse Instance { get; } = new();

    private WnbaV3ScoresAreGamesInProgressErrorResponse()
    {
    }

    public Task<WnbaV3ScoresAreGamesInProgressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresAreGamesInProgressError.Create(response, ct);
}
