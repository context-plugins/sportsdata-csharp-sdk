using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsData.Core.ErrorResponse;
using SportsData.Core.Models;
using SportsData.Models;

namespace SportsData.Errors;

public sealed class CbbV3ScoresGamesByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresGamesByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresGamesByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresGamesByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresGamesByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresGamesByDateLiveFinalErrorResponse : IErrorResponse<CbbV3ScoresGamesByDateLiveFinalError>
{
    public static CbbV3ScoresGamesByDateLiveFinalErrorResponse Instance { get; } = new();

    private CbbV3ScoresGamesByDateLiveFinalErrorResponse()
    {
    }

    public Task<CbbV3ScoresGamesByDateLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresGamesByDateLiveFinalError.Create(response, ct);
}
