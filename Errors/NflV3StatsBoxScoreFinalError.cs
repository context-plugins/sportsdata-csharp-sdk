using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsBoxScoreFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsBoxScoreFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsBoxScoreFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsBoxScoreFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsBoxScoreFinalError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsBoxScoreFinalErrorResponse : IErrorResponse<NflV3StatsBoxScoreFinalError>
{
    public static NflV3StatsBoxScoreFinalErrorResponse Instance { get; } = new();

    private NflV3StatsBoxScoreFinalErrorResponse()
    {
    }

    public Task<NflV3StatsBoxScoreFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsBoxScoreFinalError.Create(response, ct);
}
