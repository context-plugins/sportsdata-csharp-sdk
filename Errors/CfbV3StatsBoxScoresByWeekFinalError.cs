using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3StatsBoxScoresByWeekFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3StatsBoxScoresByWeekFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3StatsBoxScoresByWeekFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3StatsBoxScoresByWeekFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3StatsBoxScoresByWeekFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3StatsBoxScoresByWeekFinalErrorResponse : IErrorResponse<CfbV3StatsBoxScoresByWeekFinalError>
{
    public static CfbV3StatsBoxScoresByWeekFinalErrorResponse Instance { get; } = new();

    private CfbV3StatsBoxScoresByWeekFinalErrorResponse()
    {
    }

    public Task<CfbV3StatsBoxScoresByWeekFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3StatsBoxScoresByWeekFinalError.Create(response, ct);
}
