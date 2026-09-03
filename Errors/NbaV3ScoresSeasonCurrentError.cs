using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresSeasonCurrentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresSeasonCurrentError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresSeasonCurrentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresSeasonCurrentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresSeasonCurrentError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresSeasonCurrentErrorResponse : IErrorResponse<NbaV3ScoresSeasonCurrentError>
{
    public static NbaV3ScoresSeasonCurrentErrorResponse Instance { get; } = new();

    private NbaV3ScoresSeasonCurrentErrorResponse()
    {
    }

    public Task<NbaV3ScoresSeasonCurrentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresSeasonCurrentError.Create(response, ct);
}
