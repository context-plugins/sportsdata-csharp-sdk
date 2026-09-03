using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3PbpPlayByPlayDeltaError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3PbpPlayByPlayDeltaError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3PbpPlayByPlayDeltaError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3PbpPlayByPlayDeltaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3PbpPlayByPlayDeltaError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3PbpPlayByPlayDeltaErrorResponse : IErrorResponse<NflV3PbpPlayByPlayDeltaError>
{
    public static NflV3PbpPlayByPlayDeltaErrorResponse Instance { get; } = new();

    private NflV3PbpPlayByPlayDeltaErrorResponse()
    {
    }

    public Task<NflV3PbpPlayByPlayDeltaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3PbpPlayByPlayDeltaError.Create(response, ct);
}
