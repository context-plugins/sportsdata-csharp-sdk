using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsBoxScoresByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsBoxScoresByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsBoxScoresByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsBoxScoresByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsBoxScoresByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsBoxScoresByDateFinalErrorResponse : IErrorResponse<MlbV3StatsBoxScoresByDateFinalError>
{
    public static MlbV3StatsBoxScoresByDateFinalErrorResponse Instance { get; } = new();

    private MlbV3StatsBoxScoresByDateFinalErrorResponse()
    {
    }

    public Task<MlbV3StatsBoxScoresByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsBoxScoresByDateFinalError.Create(response, ct);
}
