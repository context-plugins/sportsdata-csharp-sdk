using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3PbpPlayByPlayLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3PbpPlayByPlayLiveFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3PbpPlayByPlayLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3PbpPlayByPlayLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3PbpPlayByPlayLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3PbpPlayByPlayLiveFinalErrorResponse : IErrorResponse<NflV3PbpPlayByPlayLiveFinalError>
{
    public static NflV3PbpPlayByPlayLiveFinalErrorResponse Instance { get; } = new();

    private NflV3PbpPlayByPlayLiveFinalErrorResponse()
    {
    }

    public Task<NflV3PbpPlayByPlayLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3PbpPlayByPlayLiveFinalError.Create(response, ct);
}
