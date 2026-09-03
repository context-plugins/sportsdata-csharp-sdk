using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4ScoresMembershipsByCanceledError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4ScoresMembershipsByCanceledError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4ScoresMembershipsByCanceledError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4ScoresMembershipsByCanceledError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4ScoresMembershipsByCanceledError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4ScoresMembershipsByCanceledErrorResponse : IErrorResponse<SoccerV4ScoresMembershipsByCanceledError>
{
    public static SoccerV4ScoresMembershipsByCanceledErrorResponse Instance { get; } = new();

    private SoccerV4ScoresMembershipsByCanceledErrorResponse()
    {
    }

    public Task<SoccerV4ScoresMembershipsByCanceledError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4ScoresMembershipsByCanceledError.Create(response, ct);
}
