using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ProjectionsProjectedPlayerGameStatsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ProjectionsProjectedPlayerGameStatsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ProjectionsProjectedPlayerGameStatsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ProjectionsProjectedPlayerGameStatsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ProjectionsProjectedPlayerGameStatsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse : IErrorResponse<NhlV3ProjectionsProjectedPlayerGameStatsByDateError>
{
    public static NhlV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse Instance { get; } = new();

    private NhlV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse()
    {
    }

    public Task<NhlV3ProjectionsProjectedPlayerGameStatsByDateError> Map(HttpResponseMessage response,
        CancellationToken ct) => NhlV3ProjectionsProjectedPlayerGameStatsByDateError.Create(response, ct);
}
