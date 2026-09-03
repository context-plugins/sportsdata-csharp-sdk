using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3PbpPlayByPlayDeltaError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3PbpPlayByPlayDeltaError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3PbpPlayByPlayDeltaError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3PbpPlayByPlayDeltaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3PbpPlayByPlayDeltaError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3PbpPlayByPlayDeltaErrorResponse : IErrorResponse<NbaV3PbpPlayByPlayDeltaError>
{
    public static NbaV3PbpPlayByPlayDeltaErrorResponse Instance { get; } = new();

    private NbaV3PbpPlayByPlayDeltaErrorResponse()
    {
    }

    public Task<NbaV3PbpPlayByPlayDeltaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3PbpPlayByPlayDeltaError.Create(response, ct);
}
