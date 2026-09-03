using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerGameStatsByWeekLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerGameStatsByWeekLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerGameStatsByWeekLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerGameStatsByWeekLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerGameStatsByWeekLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerGameStatsByWeekLiveFinalErrorResponse : IErrorResponse<NflV3StatsPlayerGameStatsByWeekLiveFinalError>
{
    public static NflV3StatsPlayerGameStatsByWeekLiveFinalErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerGameStatsByWeekLiveFinalErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerGameStatsByWeekLiveFinalError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3StatsPlayerGameStatsByWeekLiveFinalError.Create(response, ct);
}
