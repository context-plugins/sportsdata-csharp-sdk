using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingErrorResponse : IErrorResponse<MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>
{
    public static MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingErrorResponse Instance { get; } = new();

    private MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingErrorResponse()
    {
    }

    public Task<MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError> Map(HttpResponseMessage response,
        CancellationToken ct) => MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.Create(response, ct);
}
