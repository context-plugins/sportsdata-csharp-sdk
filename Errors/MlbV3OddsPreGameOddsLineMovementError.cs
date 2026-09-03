using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsPreGameOddsLineMovementError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsPreGameOddsLineMovementError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsPreGameOddsLineMovementError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsPreGameOddsLineMovementError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsPreGameOddsLineMovementError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsPreGameOddsLineMovementErrorResponse : IErrorResponse<MlbV3OddsPreGameOddsLineMovementError>
{
    public static MlbV3OddsPreGameOddsLineMovementErrorResponse Instance { get; } = new();

    private MlbV3OddsPreGameOddsLineMovementErrorResponse()
    {
    }

    public Task<MlbV3OddsPreGameOddsLineMovementError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsPreGameOddsLineMovementError.Create(response, ct);
}
