using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3StatsBoxScoresByDateLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3StatsBoxScoresByDateLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3StatsBoxScoresByDateLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3StatsBoxScoresByDateLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3StatsBoxScoresByDateLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3StatsBoxScoresByDateLiveFinalErrorResponse : IErrorResponse<CbbV3StatsBoxScoresByDateLiveFinalError>
{
    public static CbbV3StatsBoxScoresByDateLiveFinalErrorResponse Instance { get; } = new();

    private CbbV3StatsBoxScoresByDateLiveFinalErrorResponse()
    {
    }

    public Task<CbbV3StatsBoxScoresByDateLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3StatsBoxScoresByDateLiveFinalError.Create(response, ct);
}
