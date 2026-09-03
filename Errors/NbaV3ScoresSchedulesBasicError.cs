using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresSchedulesBasicError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresSchedulesBasicError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresSchedulesBasicError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresSchedulesBasicError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresSchedulesBasicError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresSchedulesBasicErrorResponse : IErrorResponse<NbaV3ScoresSchedulesBasicError>
{
    public static NbaV3ScoresSchedulesBasicErrorResponse Instance { get; } = new();

    private NbaV3ScoresSchedulesBasicErrorResponse()
    {
    }

    public Task<NbaV3ScoresSchedulesBasicError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresSchedulesBasicError.Create(response, ct);
}
