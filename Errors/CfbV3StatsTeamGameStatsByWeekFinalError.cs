using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3StatsTeamGameStatsByWeekFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3StatsTeamGameStatsByWeekFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3StatsTeamGameStatsByWeekFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3StatsTeamGameStatsByWeekFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3StatsTeamGameStatsByWeekFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3StatsTeamGameStatsByWeekFinalErrorResponse : IErrorResponse<CfbV3StatsTeamGameStatsByWeekFinalError>
{
    public static CfbV3StatsTeamGameStatsByWeekFinalErrorResponse Instance { get; } = new();

    private CfbV3StatsTeamGameStatsByWeekFinalErrorResponse()
    {
    }

    public Task<CfbV3StatsTeamGameStatsByWeekFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3StatsTeamGameStatsByWeekFinalError.Create(response, ct);
}
