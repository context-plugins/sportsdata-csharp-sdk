using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3PbpPlayByPlayLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3PbpPlayByPlayLiveFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3PbpPlayByPlayLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3PbpPlayByPlayLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3PbpPlayByPlayLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3PbpPlayByPlayLiveFinalErrorResponse : IErrorResponse<MlbV3PbpPlayByPlayLiveFinalError>
{
    public static MlbV3PbpPlayByPlayLiveFinalErrorResponse Instance { get; } = new();

    private MlbV3PbpPlayByPlayLiveFinalErrorResponse()
    {
    }

    public Task<MlbV3PbpPlayByPlayLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3PbpPlayByPlayLiveFinalError.Create(response, ct);
}
