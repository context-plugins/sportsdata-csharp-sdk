using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresGamesByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresGamesByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresGamesByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresGamesByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresGamesByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresGamesByDateLiveFinalErrorResponse : IErrorResponse<NbaV3ScoresGamesByDateLiveFinalError>
{
    public static NbaV3ScoresGamesByDateLiveFinalErrorResponse Instance { get; } = new();

    private NbaV3ScoresGamesByDateLiveFinalErrorResponse()
    {
    }

    public Task<NbaV3ScoresGamesByDateLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresGamesByDateLiveFinalError.Create(response, ct);
}
