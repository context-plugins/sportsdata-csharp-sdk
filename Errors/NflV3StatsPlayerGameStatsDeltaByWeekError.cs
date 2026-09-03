using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerGameStatsDeltaByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerGameStatsDeltaByWeekError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerGameStatsDeltaByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerGameStatsDeltaByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerGameStatsDeltaByWeekError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerGameStatsDeltaByWeekErrorResponse : IErrorResponse<NflV3StatsPlayerGameStatsDeltaByWeekError>
{
    public static NflV3StatsPlayerGameStatsDeltaByWeekErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerGameStatsDeltaByWeekErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerGameStatsDeltaByWeekError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsPlayerGameStatsDeltaByWeekError.Create(response, ct);
}
