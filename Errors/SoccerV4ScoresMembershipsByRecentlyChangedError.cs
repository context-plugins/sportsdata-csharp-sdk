using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresMembershipsByRecentlyChangedError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresMembershipsByRecentlyChangedError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresMembershipsByRecentlyChangedError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresMembershipsByRecentlyChangedError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresMembershipsByRecentlyChangedError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresMembershipsByRecentlyChangedErrorResponse : IErrorResponse<SoccerV4ScoresMembershipsByRecentlyChangedError>
{
    public static SoccerV4ScoresMembershipsByRecentlyChangedErrorResponse Instance { get; } = new();

    private SoccerV4ScoresMembershipsByRecentlyChangedErrorResponse()
    {
    }

    public Task<SoccerV4ScoresMembershipsByRecentlyChangedError> Map(HttpResponseMessage response,
        CancellationToken ct) => SoccerV4ScoresMembershipsByRecentlyChangedError.Create(response, ct);
}
