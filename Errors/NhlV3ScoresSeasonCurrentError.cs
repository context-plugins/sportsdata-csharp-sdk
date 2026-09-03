using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresSeasonCurrentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresSeasonCurrentError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresSeasonCurrentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresSeasonCurrentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresSeasonCurrentError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresSeasonCurrentErrorResponse : IErrorResponse<NhlV3ScoresSeasonCurrentError>
{
    public static NhlV3ScoresSeasonCurrentErrorResponse Instance { get; } = new();

    private NhlV3ScoresSeasonCurrentErrorResponse()
    {
    }

    public Task<NhlV3ScoresSeasonCurrentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresSeasonCurrentError.Create(response, ct);
}
