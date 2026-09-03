using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3PbpPlayByPlayFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3PbpPlayByPlayFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3PbpPlayByPlayFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3PbpPlayByPlayFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3PbpPlayByPlayFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3PbpPlayByPlayFinalErrorResponse : IErrorResponse<NflV3PbpPlayByPlayFinalError>
{
    public static NflV3PbpPlayByPlayFinalErrorResponse Instance { get; } = new();

    private NflV3PbpPlayByPlayFinalErrorResponse()
    {
    }

    public Task<NflV3PbpPlayByPlayFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3PbpPlayByPlayFinalError.Create(response, ct);
}
