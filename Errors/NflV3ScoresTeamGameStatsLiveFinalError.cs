using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresTeamGameStatsLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresTeamGameStatsLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresTeamGameStatsLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresTeamGameStatsLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresTeamGameStatsLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresTeamGameStatsLiveFinalErrorResponse : IErrorResponse<NflV3ScoresTeamGameStatsLiveFinalError>
{
    public static NflV3ScoresTeamGameStatsLiveFinalErrorResponse Instance { get; } = new();

    private NflV3ScoresTeamGameStatsLiveFinalErrorResponse()
    {
    }

    public Task<NflV3ScoresTeamGameStatsLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresTeamGameStatsLiveFinalError.Create(response, ct);
}
