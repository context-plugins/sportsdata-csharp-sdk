using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ProjectionsStartingLineupsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ProjectionsStartingLineupsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ProjectionsStartingLineupsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ProjectionsStartingLineupsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ProjectionsStartingLineupsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ProjectionsStartingLineupsByDateErrorResponse : IErrorResponse<NbaV3ProjectionsStartingLineupsByDateError>
{
    public static NbaV3ProjectionsStartingLineupsByDateErrorResponse Instance { get; } = new();

    private NbaV3ProjectionsStartingLineupsByDateErrorResponse()
    {
    }

    public Task<NbaV3ProjectionsStartingLineupsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ProjectionsStartingLineupsByDateError.Create(response, ct);
}
