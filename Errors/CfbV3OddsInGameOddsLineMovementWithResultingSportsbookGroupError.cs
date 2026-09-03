using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupErrorResponse : IErrorResponse<CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>
{
    public static CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupErrorResponse Instance { get; } = new();

    private CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupErrorResponse()
    {
    }

    public Task<CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.Create(response, ct);
}
