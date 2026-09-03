using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3StatsBoxScoresByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3StatsBoxScoresByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3StatsBoxScoresByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3StatsBoxScoresByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3StatsBoxScoresByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3StatsBoxScoresByDateFinalErrorResponse : IErrorResponse<CbbV3StatsBoxScoresByDateFinalError>
{
    public static CbbV3StatsBoxScoresByDateFinalErrorResponse Instance { get; } = new();

    private CbbV3StatsBoxScoresByDateFinalErrorResponse()
    {
    }

    public Task<CbbV3StatsBoxScoresByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3StatsBoxScoresByDateFinalError.Create(response, ct);
}
