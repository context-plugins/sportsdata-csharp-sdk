using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ProjectionsDfsSlatesByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ProjectionsDfsSlatesByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ProjectionsDfsSlatesByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ProjectionsDfsSlatesByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ProjectionsDfsSlatesByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ProjectionsDfsSlatesByDateErrorResponse : IErrorResponse<NhlV3ProjectionsDfsSlatesByDateError>
{
    public static NhlV3ProjectionsDfsSlatesByDateErrorResponse Instance { get; } = new();

    private NhlV3ProjectionsDfsSlatesByDateErrorResponse()
    {
    }

    public Task<NhlV3ProjectionsDfsSlatesByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ProjectionsDfsSlatesByDateError.Create(response, ct);
}
