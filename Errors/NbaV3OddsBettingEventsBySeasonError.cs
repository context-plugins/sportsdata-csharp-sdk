using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsBettingEventsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsBettingEventsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsBettingEventsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsBettingEventsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsBettingEventsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsBettingEventsBySeasonErrorResponse : IErrorResponse<NbaV3OddsBettingEventsBySeasonError>
{
    public static NbaV3OddsBettingEventsBySeasonErrorResponse Instance { get; } = new();

    private NbaV3OddsBettingEventsBySeasonErrorResponse()
    {
    }

    public Task<NbaV3OddsBettingEventsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3OddsBettingEventsBySeasonError.Create(response, ct);
}
