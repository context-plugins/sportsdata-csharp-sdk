using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV3OddsBettingEventsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV3OddsBettingEventsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV3OddsBettingEventsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV3OddsBettingEventsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV3OddsBettingEventsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV3OddsBettingEventsByDateErrorResponse : IErrorResponse<NascarV3OddsBettingEventsByDateError>
{
    public static NascarV3OddsBettingEventsByDateErrorResponse Instance { get; } = new();

    private NascarV3OddsBettingEventsByDateErrorResponse()
    {
    }

    public Task<NascarV3OddsBettingEventsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV3OddsBettingEventsByDateError.Create(response, ct);
}
