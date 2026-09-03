using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3PbpPlayByPlayDeltaError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3PbpPlayByPlayDeltaError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3PbpPlayByPlayDeltaError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3PbpPlayByPlayDeltaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3PbpPlayByPlayDeltaError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3PbpPlayByPlayDeltaErrorResponse : IErrorResponse<MlbV3PbpPlayByPlayDeltaError>
{
    public static MlbV3PbpPlayByPlayDeltaErrorResponse Instance { get; } = new();

    private MlbV3PbpPlayByPlayDeltaErrorResponse()
    {
    }

    public Task<MlbV3PbpPlayByPlayDeltaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3PbpPlayByPlayDeltaError.Create(response, ct);
}
