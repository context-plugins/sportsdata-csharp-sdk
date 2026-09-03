using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CwbbV3ScoresGamesByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CwbbV3ScoresGamesByDateFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CwbbV3ScoresGamesByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CwbbV3ScoresGamesByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CwbbV3ScoresGamesByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CwbbV3ScoresGamesByDateFinalErrorResponse : IErrorResponse<CwbbV3ScoresGamesByDateFinalError>
{
    public static CwbbV3ScoresGamesByDateFinalErrorResponse Instance { get; } = new();

    private CwbbV3ScoresGamesByDateFinalErrorResponse()
    {
    }

    public Task<CwbbV3ScoresGamesByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CwbbV3ScoresGamesByDateFinalError.Create(response, ct);
}
