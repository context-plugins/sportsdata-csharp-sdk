using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresScoresByWeekSimulationError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresScoresByWeekSimulationError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresScoresByWeekSimulationError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresScoresByWeekSimulationError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresScoresByWeekSimulationError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresScoresByWeekSimulationErrorResponse : IErrorResponse<NflV3ScoresScoresByWeekSimulationError>
{
    public static NflV3ScoresScoresByWeekSimulationErrorResponse Instance { get; } = new();

    private NflV3ScoresScoresByWeekSimulationErrorResponse()
    {
    }

    public Task<NflV3ScoresScoresByWeekSimulationError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresScoresByWeekSimulationError.Create(response, ct);
}
