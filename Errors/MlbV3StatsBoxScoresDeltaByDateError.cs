using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsBoxScoresDeltaByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsBoxScoresDeltaByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsBoxScoresDeltaByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsBoxScoresDeltaByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsBoxScoresDeltaByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsBoxScoresDeltaByDateErrorResponse : IErrorResponse<MlbV3StatsBoxScoresDeltaByDateError>
{
    public static MlbV3StatsBoxScoresDeltaByDateErrorResponse Instance { get; } = new();

    private MlbV3StatsBoxScoresDeltaByDateErrorResponse()
    {
    }

    public Task<MlbV3StatsBoxScoresDeltaByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsBoxScoresDeltaByDateError.Create(response, ct);
}
