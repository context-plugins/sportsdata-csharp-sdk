using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresSeasonCurrentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresSeasonCurrentError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresSeasonCurrentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresSeasonCurrentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresSeasonCurrentError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresSeasonCurrentErrorResponse : IErrorResponse<WnbaV3ScoresSeasonCurrentError>
{
    public static WnbaV3ScoresSeasonCurrentErrorResponse Instance { get; } = new();

    private WnbaV3ScoresSeasonCurrentErrorResponse()
    {
    }

    public Task<WnbaV3ScoresSeasonCurrentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresSeasonCurrentError.Create(response, ct);
}
