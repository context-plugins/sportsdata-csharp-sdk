using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresTeamGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresTeamGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresTeamGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresTeamGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresTeamGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresTeamGameStatsByDateFinalErrorResponse : IErrorResponse<MlbV3ScoresTeamGameStatsByDateFinalError>
{
    public static MlbV3ScoresTeamGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private MlbV3ScoresTeamGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<MlbV3ScoresTeamGameStatsByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresTeamGameStatsByDateFinalError.Create(response, ct);
}
