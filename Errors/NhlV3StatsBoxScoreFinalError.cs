using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3StatsBoxScoreFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3StatsBoxScoreFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3StatsBoxScoreFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3StatsBoxScoreFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3StatsBoxScoreFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3StatsBoxScoreFinalErrorResponse : IErrorResponse<NhlV3StatsBoxScoreFinalError>
{
    public static NhlV3StatsBoxScoreFinalErrorResponse Instance { get; } = new();

    private NhlV3StatsBoxScoreFinalErrorResponse()
    {
    }

    public Task<NhlV3StatsBoxScoreFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3StatsBoxScoreFinalError.Create(response, ct);
}
