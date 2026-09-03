using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3OddsBettingEventsUpcomingError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3OddsBettingEventsUpcomingError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3OddsBettingEventsUpcomingError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3OddsBettingEventsUpcomingError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3OddsBettingEventsUpcomingError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3OddsBettingEventsUpcomingErrorResponse : IErrorResponse<MmaV3OddsBettingEventsUpcomingError>
{
    public static MmaV3OddsBettingEventsUpcomingErrorResponse Instance { get; } = new();

    private MmaV3OddsBettingEventsUpcomingErrorResponse()
    {
    }

    public Task<MmaV3OddsBettingEventsUpcomingError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3OddsBettingEventsUpcomingError.Create(response, ct);
}
