using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsBoxScoresDeltaByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsBoxScoresDeltaByWeekError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsBoxScoresDeltaByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsBoxScoresDeltaByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsBoxScoresDeltaByWeekError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsBoxScoresDeltaByWeekErrorResponse : IErrorResponse<NflV3StatsBoxScoresDeltaByWeekError>
{
    public static NflV3StatsBoxScoresDeltaByWeekErrorResponse Instance { get; } = new();

    private NflV3StatsBoxScoresDeltaByWeekErrorResponse()
    {
    }

    public Task<NflV3StatsBoxScoresDeltaByWeekError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsBoxScoresDeltaByWeekError.Create(response, ct);
}
