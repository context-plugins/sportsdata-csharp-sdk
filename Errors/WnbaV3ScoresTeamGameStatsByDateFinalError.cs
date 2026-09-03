using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresTeamGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresTeamGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresTeamGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresTeamGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresTeamGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresTeamGameStatsByDateFinalErrorResponse : IErrorResponse<WnbaV3ScoresTeamGameStatsByDateFinalError>
{
    public static WnbaV3ScoresTeamGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private WnbaV3ScoresTeamGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<WnbaV3ScoresTeamGameStatsByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresTeamGameStatsByDateFinalError.Create(response, ct);
}
