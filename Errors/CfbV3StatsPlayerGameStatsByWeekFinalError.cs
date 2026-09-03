using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3StatsPlayerGameStatsByWeekFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3StatsPlayerGameStatsByWeekFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3StatsPlayerGameStatsByWeekFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3StatsPlayerGameStatsByWeekFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3StatsPlayerGameStatsByWeekFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3StatsPlayerGameStatsByWeekFinalErrorResponse : IErrorResponse<CfbV3StatsPlayerGameStatsByWeekFinalError>
{
    public static CfbV3StatsPlayerGameStatsByWeekFinalErrorResponse Instance { get; } = new();

    private CfbV3StatsPlayerGameStatsByWeekFinalErrorResponse()
    {
    }

    public Task<CfbV3StatsPlayerGameStatsByWeekFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3StatsPlayerGameStatsByWeekFinalError.Create(response, ct);
}
