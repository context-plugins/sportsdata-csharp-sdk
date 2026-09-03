using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3HeadshotsHeadshotsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3HeadshotsHeadshotsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3HeadshotsHeadshotsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3HeadshotsHeadshotsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3HeadshotsHeadshotsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3HeadshotsHeadshotsErrorResponse : IErrorResponse<NhlV3HeadshotsHeadshotsError>
{
    public static NhlV3HeadshotsHeadshotsErrorResponse Instance { get; } = new();

    private NhlV3HeadshotsHeadshotsErrorResponse()
    {
    }

    public Task<NhlV3HeadshotsHeadshotsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3HeadshotsHeadshotsError.Create(response, ct);
}
