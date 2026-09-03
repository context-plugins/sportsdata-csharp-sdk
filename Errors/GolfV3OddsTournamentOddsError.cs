using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsTournamentOddsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsTournamentOddsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsTournamentOddsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsTournamentOddsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsTournamentOddsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsTournamentOddsErrorResponse : IErrorResponse<GolfV3OddsTournamentOddsError>
{
    public static GolfV3OddsTournamentOddsErrorResponse Instance { get; } = new();

    private GolfV3OddsTournamentOddsErrorResponse()
    {
    }

    public Task<GolfV3OddsTournamentOddsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV3OddsTournamentOddsError.Create(response, ct);
}
