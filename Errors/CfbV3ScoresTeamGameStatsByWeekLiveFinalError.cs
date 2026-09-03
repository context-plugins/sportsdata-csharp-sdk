using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3ScoresTeamGameStatsByWeekLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3ScoresTeamGameStatsByWeekLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3ScoresTeamGameStatsByWeekLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3ScoresTeamGameStatsByWeekLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3ScoresTeamGameStatsByWeekLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3ScoresTeamGameStatsByWeekLiveFinalErrorResponse : IErrorResponse<CfbV3ScoresTeamGameStatsByWeekLiveFinalError>
{
    public static CfbV3ScoresTeamGameStatsByWeekLiveFinalErrorResponse Instance { get; } = new();

    private CfbV3ScoresTeamGameStatsByWeekLiveFinalErrorResponse()
    {
    }

    public Task<CfbV3ScoresTeamGameStatsByWeekLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => CfbV3ScoresTeamGameStatsByWeekLiveFinalError.Create(response, ct);
}
