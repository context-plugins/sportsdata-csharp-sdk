using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3OddsEventFightOddsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3OddsEventFightOddsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3OddsEventFightOddsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3OddsEventFightOddsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3OddsEventFightOddsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3OddsEventFightOddsErrorResponse : IErrorResponse<MmaV3OddsEventFightOddsError>
{
    public static MmaV3OddsEventFightOddsErrorResponse Instance { get; } = new();

    private MmaV3OddsEventFightOddsErrorResponse()
    {
    }

    public Task<MmaV3OddsEventFightOddsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3OddsEventFightOddsError.Create(response, ct);
}
