using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV3OddsBettingEventsBySeasonError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV3OddsBettingEventsBySeasonError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV3OddsBettingEventsBySeasonError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV3OddsBettingEventsBySeasonError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV3OddsBettingEventsBySeasonError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV3OddsBettingEventsBySeasonErrorResponse : IErrorResponse<NascarV3OddsBettingEventsBySeasonError>
{
    public static NascarV3OddsBettingEventsBySeasonErrorResponse Instance { get; } = new();

    private NascarV3OddsBettingEventsBySeasonErrorResponse()
    {
    }

    public Task<NascarV3OddsBettingEventsBySeasonError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV3OddsBettingEventsBySeasonError.Create(response, ct);
}
