using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresAreGamesInProgressError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresAreGamesInProgressError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresAreGamesInProgressError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresAreGamesInProgressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresAreGamesInProgressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresAreGamesInProgressErrorResponse : IErrorResponse<MlbV3ScoresAreGamesInProgressError>
{
    public static MlbV3ScoresAreGamesInProgressErrorResponse Instance { get; } = new();

    private MlbV3ScoresAreGamesInProgressErrorResponse()
    {
    }

    public Task<MlbV3ScoresAreGamesInProgressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresAreGamesInProgressError.Create(response, ct);
}
