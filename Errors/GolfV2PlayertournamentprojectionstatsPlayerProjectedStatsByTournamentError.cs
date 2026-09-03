using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentErrorResponse : IErrorResponse<GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError>
{
    public static GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentErrorResponse Instance { get; } = new();

    private GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentErrorResponse()
    {
    }

    public Task<GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError.Create(response, ct);
}
