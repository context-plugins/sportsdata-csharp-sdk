using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ProjectionsDfsSlatesByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ProjectionsDfsSlatesByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ProjectionsDfsSlatesByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ProjectionsDfsSlatesByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ProjectionsDfsSlatesByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ProjectionsDfsSlatesByDateErrorResponse : IErrorResponse<SoccerV4ProjectionsDfsSlatesByDateError>
{
    public static SoccerV4ProjectionsDfsSlatesByDateErrorResponse Instance { get; } = new();

    private SoccerV4ProjectionsDfsSlatesByDateErrorResponse()
    {
    }

    public Task<SoccerV4ProjectionsDfsSlatesByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4ProjectionsDfsSlatesByDateError.Create(response, ct);
}
