using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3PbpPlayByPlayFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3PbpPlayByPlayFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3PbpPlayByPlayFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3PbpPlayByPlayFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3PbpPlayByPlayFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3PbpPlayByPlayFinalErrorResponse : IErrorResponse<NhlV3PbpPlayByPlayFinalError>
{
    public static NhlV3PbpPlayByPlayFinalErrorResponse Instance { get; } = new();

    private NhlV3PbpPlayByPlayFinalErrorResponse()
    {
    }

    public Task<NhlV3PbpPlayByPlayFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3PbpPlayByPlayFinalError.Create(response, ct);
}
