using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV3OddsTournamentOddsSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV3OddsTournamentOddsSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV3OddsTournamentOddsSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV3OddsTournamentOddsSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV3OddsTournamentOddsSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV3OddsTournamentOddsSportsbookGroupErrorResponse : IErrorResponse<GolfV3OddsTournamentOddsSportsbookGroupError>
{
    public static GolfV3OddsTournamentOddsSportsbookGroupErrorResponse Instance { get; } = new();

    private GolfV3OddsTournamentOddsSportsbookGroupErrorResponse()
    {
    }

    public Task<GolfV3OddsTournamentOddsSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) => GolfV3OddsTournamentOddsSportsbookGroupError.Create(response, ct);
}
