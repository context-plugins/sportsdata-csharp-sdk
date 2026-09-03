using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3PbpPlayByPlayLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3PbpPlayByPlayLiveFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3PbpPlayByPlayLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3PbpPlayByPlayLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3PbpPlayByPlayLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3PbpPlayByPlayLiveFinalErrorResponse : IErrorResponse<NhlV3PbpPlayByPlayLiveFinalError>
{
    public static NhlV3PbpPlayByPlayLiveFinalErrorResponse Instance { get; } = new();

    private NhlV3PbpPlayByPlayLiveFinalErrorResponse()
    {
    }

    public Task<NhlV3PbpPlayByPlayLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3PbpPlayByPlayLiveFinalError.Create(response, ct);
}
