using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresTeamGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresTeamGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresTeamGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresTeamGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresTeamGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresTeamGameStatsByDateLiveFinalErrorResponse : IErrorResponse<CbbV3ScoresTeamGameStatsByDateLiveFinalError>
{
    public static CbbV3ScoresTeamGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private CbbV3ScoresTeamGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<CbbV3ScoresTeamGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => CbbV3ScoresTeamGameStatsByDateLiveFinalError.Create(response, ct);
}
