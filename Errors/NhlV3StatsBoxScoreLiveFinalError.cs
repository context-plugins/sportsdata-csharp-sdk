using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3StatsBoxScoreLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3StatsBoxScoreLiveFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3StatsBoxScoreLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3StatsBoxScoreLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3StatsBoxScoreLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3StatsBoxScoreLiveFinalErrorResponse : IErrorResponse<NhlV3StatsBoxScoreLiveFinalError>
{
    public static NhlV3StatsBoxScoreLiveFinalErrorResponse Instance { get; } = new();

    private NhlV3StatsBoxScoreLiveFinalErrorResponse()
    {
    }

    public Task<NhlV3StatsBoxScoreLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3StatsBoxScoreLiveFinalError.Create(response, ct);
}
