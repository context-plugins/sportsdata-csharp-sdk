using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsProjectedPlayerGameStatsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsProjectedPlayerGameStatsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsProjectedPlayerGameStatsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsProjectedPlayerGameStatsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ProjectionsProjectedPlayerGameStatsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse : IErrorResponse<MlbV3ProjectionsProjectedPlayerGameStatsByDateError>
{
    public static MlbV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse Instance { get; } = new();

    private MlbV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse()
    {
    }

    public Task<MlbV3ProjectionsProjectedPlayerGameStatsByDateError> Map(HttpResponseMessage response,
        CancellationToken ct) => MlbV3ProjectionsProjectedPlayerGameStatsByDateError.Create(response, ct);
}
