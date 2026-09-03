using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresSportsbooksByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresSportsbooksByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresSportsbooksByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresSportsbooksByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresSportsbooksByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresSportsbooksByActiveErrorResponse : IErrorResponse<WnbaV3ScoresSportsbooksByActiveError>
{
    public static WnbaV3ScoresSportsbooksByActiveErrorResponse Instance { get; } = new();

    private WnbaV3ScoresSportsbooksByActiveErrorResponse()
    {
    }

    public Task<WnbaV3ScoresSportsbooksByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresSportsbooksByActiveError.Create(response, ct);
}
