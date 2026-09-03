using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresTeamGameStatsByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresTeamGameStatsByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresTeamGameStatsByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresTeamGameStatsByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresTeamGameStatsByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresTeamGameStatsByDateLiveFinalErrorResponse : IErrorResponse<NhlV3ScoresTeamGameStatsByDateLiveFinalError>
{
    public static NhlV3ScoresTeamGameStatsByDateLiveFinalErrorResponse Instance { get; } = new();

    private NhlV3ScoresTeamGameStatsByDateLiveFinalErrorResponse()
    {
    }

    public Task<NhlV3ScoresTeamGameStatsByDateLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => NhlV3ScoresTeamGameStatsByDateLiveFinalError.Create(response, ct);
}
