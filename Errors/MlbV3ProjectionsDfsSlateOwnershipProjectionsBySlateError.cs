using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateErrorResponse : IErrorResponse<MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>
{
    public static MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateErrorResponse Instance { get; } = new();

    private MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateErrorResponse()
    {
    }

    public Task<MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError> Map(HttpResponseMessage response,
        CancellationToken ct) => MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.Create(response, ct);
}
