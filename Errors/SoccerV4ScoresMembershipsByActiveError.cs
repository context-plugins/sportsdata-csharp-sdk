using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresMembershipsByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresMembershipsByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresMembershipsByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresMembershipsByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresMembershipsByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresMembershipsByActiveErrorResponse : IErrorResponse<SoccerV4ScoresMembershipsByActiveError>
{
    public static SoccerV4ScoresMembershipsByActiveErrorResponse Instance { get; } = new();

    private SoccerV4ScoresMembershipsByActiveErrorResponse()
    {
    }

    public Task<SoccerV4ScoresMembershipsByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4ScoresMembershipsByActiveError.Create(response, ct);
}
