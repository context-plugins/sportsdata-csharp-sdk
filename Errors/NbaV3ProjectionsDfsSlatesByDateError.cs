using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ProjectionsDfsSlatesByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ProjectionsDfsSlatesByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ProjectionsDfsSlatesByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ProjectionsDfsSlatesByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ProjectionsDfsSlatesByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ProjectionsDfsSlatesByDateErrorResponse : IErrorResponse<NbaV3ProjectionsDfsSlatesByDateError>
{
    public static NbaV3ProjectionsDfsSlatesByDateErrorResponse Instance { get; } = new();

    private NbaV3ProjectionsDfsSlatesByDateErrorResponse()
    {
    }

    public Task<NbaV3ProjectionsDfsSlatesByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ProjectionsDfsSlatesByDateError.Create(response, ct);
}
