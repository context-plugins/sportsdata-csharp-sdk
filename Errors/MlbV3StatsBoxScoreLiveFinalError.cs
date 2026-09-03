using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3StatsBoxScoreLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3StatsBoxScoreLiveFinalError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3StatsBoxScoreLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3StatsBoxScoreLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3StatsBoxScoreLiveFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3StatsBoxScoreLiveFinalErrorResponse : IErrorResponse<MlbV3StatsBoxScoreLiveFinalError>
{
    public static MlbV3StatsBoxScoreLiveFinalErrorResponse Instance { get; } = new();

    private MlbV3StatsBoxScoreLiveFinalErrorResponse()
    {
    }

    public Task<MlbV3StatsBoxScoreLiveFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3StatsBoxScoreLiveFinalError.Create(response, ct);
}
