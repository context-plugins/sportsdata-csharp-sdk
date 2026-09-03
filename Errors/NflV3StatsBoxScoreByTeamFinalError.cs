using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsBoxScoreByTeamFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsBoxScoreByTeamFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsBoxScoreByTeamFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsBoxScoreByTeamFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsBoxScoreByTeamFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsBoxScoreByTeamFinalErrorResponse : IErrorResponse<NflV3StatsBoxScoreByTeamFinalError>
{
    public static NflV3StatsBoxScoreByTeamFinalErrorResponse Instance { get; } = new();

    private NflV3StatsBoxScoreByTeamFinalErrorResponse()
    {
    }

    public Task<NflV3StatsBoxScoreByTeamFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsBoxScoreByTeamFinalError.Create(response, ct);
}
