using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsStartingLineupsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsStartingLineupsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsStartingLineupsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsStartingLineupsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ProjectionsStartingLineupsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ProjectionsStartingLineupsByDateErrorResponse : IErrorResponse<MlbV3ProjectionsStartingLineupsByDateError>
{
    public static MlbV3ProjectionsStartingLineupsByDateErrorResponse Instance { get; } = new();

    private MlbV3ProjectionsStartingLineupsByDateErrorResponse()
    {
    }

    public Task<MlbV3ProjectionsStartingLineupsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ProjectionsStartingLineupsByDateError.Create(response, ct);
}
