using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsBoxScoresSimulationError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsBoxScoresSimulationError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsBoxScoresSimulationError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsBoxScoresSimulationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsBoxScoresSimulationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsBoxScoresSimulationErrorResponse : IErrorResponse<NflV3StatsBoxScoresSimulationError>
{
    public static NflV3StatsBoxScoresSimulationErrorResponse Instance { get; } = new();

    private NflV3StatsBoxScoresSimulationErrorResponse()
    {
    }

    public Task<NflV3StatsBoxScoresSimulationError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsBoxScoresSimulationError.Create(response, ct);
}
