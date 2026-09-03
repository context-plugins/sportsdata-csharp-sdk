using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresPlayerProfilesByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresPlayerProfilesByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresPlayerProfilesByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresPlayerProfilesByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresPlayerProfilesByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresPlayerProfilesByActiveErrorResponse : IErrorResponse<NbaV3ScoresPlayerProfilesByActiveError>
{
    public static NbaV3ScoresPlayerProfilesByActiveErrorResponse Instance { get; } = new();

    private NbaV3ScoresPlayerProfilesByActiveErrorResponse()
    {
    }

    public Task<NbaV3ScoresPlayerProfilesByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresPlayerProfilesByActiveError.Create(response, ct);
}
