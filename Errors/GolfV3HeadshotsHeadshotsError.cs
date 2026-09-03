using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3HeadshotsHeadshotsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3HeadshotsHeadshotsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3HeadshotsHeadshotsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3HeadshotsHeadshotsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3HeadshotsHeadshotsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3HeadshotsHeadshotsErrorResponse : IErrorResponse<GolfV3HeadshotsHeadshotsError>
{
    public static GolfV3HeadshotsHeadshotsErrorResponse Instance { get; } = new();

    private GolfV3HeadshotsHeadshotsErrorResponse()
    {
    }

    public Task<GolfV3HeadshotsHeadshotsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV3HeadshotsHeadshotsError.Create(response, ct);
}
