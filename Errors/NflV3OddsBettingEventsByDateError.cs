using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3OddsBettingEventsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3OddsBettingEventsByDateError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3OddsBettingEventsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3OddsBettingEventsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3OddsBettingEventsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3OddsBettingEventsByDateErrorResponse : IErrorResponse<NflV3OddsBettingEventsByDateError>
{
    public static NflV3OddsBettingEventsByDateErrorResponse Instance { get; } = new();

    private NflV3OddsBettingEventsByDateErrorResponse()
    {
    }

    public Task<NflV3OddsBettingEventsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3OddsBettingEventsByDateError.Create(response, ct);
}
