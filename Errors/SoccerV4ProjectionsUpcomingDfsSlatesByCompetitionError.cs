using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionErrorResponse : IErrorResponse<SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError>
{
    public static SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionErrorResponse Instance { get; } = new();

    private SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionErrorResponse()
    {
    }

    public Task<SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError.Create(response, ct);
}
