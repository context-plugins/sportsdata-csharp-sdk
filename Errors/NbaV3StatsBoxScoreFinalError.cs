using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsBoxScoreFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsBoxScoreFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsBoxScoreFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsBoxScoreFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsBoxScoreFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsBoxScoreFinalErrorResponse : IErrorResponse<NbaV3StatsBoxScoreFinalError>
{
    public static NbaV3StatsBoxScoreFinalErrorResponse Instance { get; } = new();

    private NbaV3StatsBoxScoreFinalErrorResponse()
    {
    }

    public Task<NbaV3StatsBoxScoreFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3StatsBoxScoreFinalError.Create(response, ct);
}
