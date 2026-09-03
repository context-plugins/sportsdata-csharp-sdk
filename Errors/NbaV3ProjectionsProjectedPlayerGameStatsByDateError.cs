using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ProjectionsProjectedPlayerGameStatsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ProjectionsProjectedPlayerGameStatsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ProjectionsProjectedPlayerGameStatsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ProjectionsProjectedPlayerGameStatsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ProjectionsProjectedPlayerGameStatsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse : IErrorResponse<NbaV3ProjectionsProjectedPlayerGameStatsByDateError>
{
    public static NbaV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse Instance { get; } = new();

    private NbaV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse()
    {
    }

    public Task<NbaV3ProjectionsProjectedPlayerGameStatsByDateError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3ProjectionsProjectedPlayerGameStatsByDateError.Create(response, ct);
}
