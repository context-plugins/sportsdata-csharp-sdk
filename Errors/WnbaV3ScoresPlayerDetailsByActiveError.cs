using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresPlayerDetailsByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresPlayerDetailsByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresPlayerDetailsByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresPlayerDetailsByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresPlayerDetailsByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresPlayerDetailsByActiveErrorResponse : IErrorResponse<WnbaV3ScoresPlayerDetailsByActiveError>
{
    public static WnbaV3ScoresPlayerDetailsByActiveErrorResponse Instance { get; } = new();

    private WnbaV3ScoresPlayerDetailsByActiveErrorResponse()
    {
    }

    public Task<WnbaV3ScoresPlayerDetailsByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresPlayerDetailsByActiveError.Create(response, ct);
}
