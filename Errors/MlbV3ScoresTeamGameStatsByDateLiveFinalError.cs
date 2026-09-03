using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresTeamGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresTeamGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresTeamGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresTeamGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresTeamGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresTeamGameStatsByDateLiveFinalErrorResponse : IErrorResponse<MlbV3ScoresTeamGameStatsByDateLiveFinalError>
{
    public static MlbV3ScoresTeamGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private MlbV3ScoresTeamGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<MlbV3ScoresTeamGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => MlbV3ScoresTeamGameStatsByDateLiveFinalError.Create(response, ct);
}
