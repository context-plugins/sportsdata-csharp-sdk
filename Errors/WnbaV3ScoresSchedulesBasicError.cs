using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresSchedulesBasicError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresSchedulesBasicError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresSchedulesBasicError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresSchedulesBasicError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresSchedulesBasicError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresSchedulesBasicErrorResponse : IErrorResponse<WnbaV3ScoresSchedulesBasicError>
{
    public static WnbaV3ScoresSchedulesBasicErrorResponse Instance { get; } = new();

    private WnbaV3ScoresSchedulesBasicErrorResponse()
    {
    }

    public Task<WnbaV3ScoresSchedulesBasicError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresSchedulesBasicError.Create(response, ct);
}
