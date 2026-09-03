using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresGamesBySeasonFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresGamesBySeasonFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresGamesBySeasonFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresGamesBySeasonFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresGamesBySeasonFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresGamesBySeasonFinalErrorResponse : IErrorResponse<CbbV3ScoresGamesBySeasonFinalError>
{
    public static CbbV3ScoresGamesBySeasonFinalErrorResponse Instance { get; } = new();

    private CbbV3ScoresGamesBySeasonFinalErrorResponse()
    {
    }

    public Task<CbbV3ScoresGamesBySeasonFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresGamesBySeasonFinalError.Create(response, ct);
}
