using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateErrorResponse : IErrorResponse<NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>
{
    public static NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateErrorResponse Instance { get; } = new();

    private NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateErrorResponse()
    {
    }

    public Task<NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.Create(response, ct);
}
