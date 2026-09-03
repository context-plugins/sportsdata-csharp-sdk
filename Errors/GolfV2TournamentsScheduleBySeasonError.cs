using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2TournamentsScheduleBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2TournamentsScheduleBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2TournamentsScheduleBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2TournamentsScheduleBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2TournamentsScheduleBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2TournamentsScheduleBySeasonErrorResponse : IErrorResponse<GolfV2TournamentsScheduleBySeasonError>
{
    public static GolfV2TournamentsScheduleBySeasonErrorResponse Instance { get; } = new();

    private GolfV2TournamentsScheduleBySeasonErrorResponse()
    {
    }

    public Task<GolfV2TournamentsScheduleBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV2TournamentsScheduleBySeasonError.Create(response, ct);
}
