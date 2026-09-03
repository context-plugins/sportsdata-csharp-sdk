using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsDfsSlatesByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsDfsSlatesByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsDfsSlatesByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsDfsSlatesByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ProjectionsDfsSlatesByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ProjectionsDfsSlatesByDateErrorResponse : IErrorResponse<MlbV3ProjectionsDfsSlatesByDateError>
{
    public static MlbV3ProjectionsDfsSlatesByDateErrorResponse Instance { get; } = new();

    private MlbV3ProjectionsDfsSlatesByDateErrorResponse()
    {
    }

    public Task<MlbV3ProjectionsDfsSlatesByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ProjectionsDfsSlatesByDateError.Create(response, ct);
}
