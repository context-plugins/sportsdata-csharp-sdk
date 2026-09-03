using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsBoxScoresByWeekFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsBoxScoresByWeekFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsBoxScoresByWeekFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsBoxScoresByWeekFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsBoxScoresByWeekFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsBoxScoresByWeekFinalErrorResponse : IErrorResponse<NflV3StatsBoxScoresByWeekFinalError>
{
    public static NflV3StatsBoxScoresByWeekFinalErrorResponse Instance { get; } = new();

    private NflV3StatsBoxScoresByWeekFinalErrorResponse()
    {
    }

    public Task<NflV3StatsBoxScoresByWeekFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsBoxScoresByWeekFinalError.Create(response, ct);
}
