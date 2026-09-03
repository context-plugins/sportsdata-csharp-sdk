using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingErrorResponse : IErrorResponse<NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>
{
    public static NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingErrorResponse Instance { get; } = new();

    private NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingErrorResponse()
    {
    }

    public Task<NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.Create(response, ct);
}
