using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3StatsBoxScoresDeltaByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3StatsBoxScoresDeltaByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3StatsBoxScoresDeltaByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3StatsBoxScoresDeltaByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3StatsBoxScoresDeltaByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3StatsBoxScoresDeltaByDateErrorResponse : IErrorResponse<CbbV3StatsBoxScoresDeltaByDateError>
{
    public static CbbV3StatsBoxScoresDeltaByDateErrorResponse Instance { get; } = new();

    private CbbV3StatsBoxScoresDeltaByDateErrorResponse()
    {
    }

    public Task<CbbV3StatsBoxScoresDeltaByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3StatsBoxScoresDeltaByDateError.Create(response, ct);
}
