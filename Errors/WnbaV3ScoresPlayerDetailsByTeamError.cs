using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresPlayerDetailsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresPlayerDetailsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresPlayerDetailsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresPlayerDetailsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresPlayerDetailsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresPlayerDetailsByTeamErrorResponse : IErrorResponse<WnbaV3ScoresPlayerDetailsByTeamError>
{
    public static WnbaV3ScoresPlayerDetailsByTeamErrorResponse Instance { get; } = new();

    private WnbaV3ScoresPlayerDetailsByTeamErrorResponse()
    {
    }

    public Task<WnbaV3ScoresPlayerDetailsByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresPlayerDetailsByTeamError.Create(response, ct);
}
