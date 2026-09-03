using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresAreGamesInProgressError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresAreGamesInProgressError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresAreGamesInProgressError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresAreGamesInProgressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresAreGamesInProgressError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresAreGamesInProgressErrorResponse : IErrorResponse<CbbV3ScoresAreGamesInProgressError>
{
    public static CbbV3ScoresAreGamesInProgressErrorResponse Instance { get; } = new();

    private CbbV3ScoresAreGamesInProgressErrorResponse()
    {
    }

    public Task<CbbV3ScoresAreGamesInProgressError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresAreGamesInProgressError.Create(response, ct);
}
