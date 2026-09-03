using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresDepthChartsGoaliesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresDepthChartsGoaliesError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresDepthChartsGoaliesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresDepthChartsGoaliesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresDepthChartsGoaliesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresDepthChartsGoaliesErrorResponse : IErrorResponse<NhlV3ScoresDepthChartsGoaliesError>
{
    public static NhlV3ScoresDepthChartsGoaliesErrorResponse Instance { get; } = new();

    private NhlV3ScoresDepthChartsGoaliesErrorResponse()
    {
    }

    public Task<NhlV3ScoresDepthChartsGoaliesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresDepthChartsGoaliesError.Create(response, ct);
}
