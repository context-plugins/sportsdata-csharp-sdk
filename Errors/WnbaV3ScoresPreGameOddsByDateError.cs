using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresPreGameOddsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresPreGameOddsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresPreGameOddsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresPreGameOddsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresPreGameOddsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresPreGameOddsByDateErrorResponse : IErrorResponse<WnbaV3ScoresPreGameOddsByDateError>
{
    public static WnbaV3ScoresPreGameOddsByDateErrorResponse Instance { get; } = new();

    private WnbaV3ScoresPreGameOddsByDateErrorResponse()
    {
    }

    public Task<WnbaV3ScoresPreGameOddsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresPreGameOddsByDateError.Create(response, ct);
}
