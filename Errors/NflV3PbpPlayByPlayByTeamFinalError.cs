using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3PbpPlayByPlayByTeamFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3PbpPlayByPlayByTeamFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3PbpPlayByPlayByTeamFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3PbpPlayByPlayByTeamFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3PbpPlayByPlayByTeamFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3PbpPlayByPlayByTeamFinalErrorResponse : IErrorResponse<NflV3PbpPlayByPlayByTeamFinalError>
{
    public static NflV3PbpPlayByPlayByTeamFinalErrorResponse Instance { get; } = new();

    private NflV3PbpPlayByPlayByTeamFinalErrorResponse()
    {
    }

    public Task<NflV3PbpPlayByPlayByTeamFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3PbpPlayByPlayByTeamFinalError.Create(response, ct);
}
