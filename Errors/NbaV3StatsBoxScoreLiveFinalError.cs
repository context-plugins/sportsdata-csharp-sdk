using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3StatsBoxScoreLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3StatsBoxScoreLiveFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3StatsBoxScoreLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3StatsBoxScoreLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3StatsBoxScoreLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3StatsBoxScoreLiveFinalErrorResponse : IErrorResponse<NbaV3StatsBoxScoreLiveFinalError>
{
    public static NbaV3StatsBoxScoreLiveFinalErrorResponse Instance { get; } = new();

    private NbaV3StatsBoxScoreLiveFinalErrorResponse()
    {
    }

    public Task<NbaV3StatsBoxScoreLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3StatsBoxScoreLiveFinalError.Create(response, ct);
}
