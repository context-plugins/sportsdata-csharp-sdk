using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3PbpPlayByPlayDeltaError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3PbpPlayByPlayDeltaError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3PbpPlayByPlayDeltaError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3PbpPlayByPlayDeltaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3PbpPlayByPlayDeltaError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3PbpPlayByPlayDeltaErrorResponse : IErrorResponse<NhlV3PbpPlayByPlayDeltaError>
{
    public static NhlV3PbpPlayByPlayDeltaErrorResponse Instance { get; } = new();

    private NhlV3PbpPlayByPlayDeltaErrorResponse()
    {
    }

    public Task<NhlV3PbpPlayByPlayDeltaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3PbpPlayByPlayDeltaError.Create(response, ct);
}
