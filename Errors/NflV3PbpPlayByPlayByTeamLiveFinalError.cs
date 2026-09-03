using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3PbpPlayByPlayByTeamLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3PbpPlayByPlayByTeamLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3PbpPlayByPlayByTeamLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3PbpPlayByPlayByTeamLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3PbpPlayByPlayByTeamLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3PbpPlayByPlayByTeamLiveFinalErrorResponse : IErrorResponse<NflV3PbpPlayByPlayByTeamLiveFinalError>
{
    public static NflV3PbpPlayByPlayByTeamLiveFinalErrorResponse Instance { get; } = new();

    private NflV3PbpPlayByPlayByTeamLiveFinalErrorResponse()
    {
    }

    public Task<NflV3PbpPlayByPlayByTeamLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3PbpPlayByPlayByTeamLiveFinalError.Create(response, ct);
}
