using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresSeasonUpcomingError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresSeasonUpcomingError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresSeasonUpcomingError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresSeasonUpcomingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresSeasonUpcomingError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresSeasonUpcomingErrorResponse : IErrorResponse<NflV3ScoresSeasonUpcomingError>
{
    public static NflV3ScoresSeasonUpcomingErrorResponse Instance { get; } = new();

    private NflV3ScoresSeasonUpcomingErrorResponse()
    {
    }

    public Task<NflV3ScoresSeasonUpcomingError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresSeasonUpcomingError.Create(response, ct);
}
