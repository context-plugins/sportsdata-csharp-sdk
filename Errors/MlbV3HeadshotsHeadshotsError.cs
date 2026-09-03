using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3HeadshotsHeadshotsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3HeadshotsHeadshotsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3HeadshotsHeadshotsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3HeadshotsHeadshotsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3HeadshotsHeadshotsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3HeadshotsHeadshotsErrorResponse : IErrorResponse<MlbV3HeadshotsHeadshotsError>
{
    public static MlbV3HeadshotsHeadshotsErrorResponse Instance { get; } = new();

    private MlbV3HeadshotsHeadshotsErrorResponse()
    {
    }

    public Task<MlbV3HeadshotsHeadshotsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3HeadshotsHeadshotsError.Create(response, ct);
}
