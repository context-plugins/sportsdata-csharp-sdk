using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2CurrentseasonSeasonCurrentError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2CurrentseasonSeasonCurrentError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2CurrentseasonSeasonCurrentError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2CurrentseasonSeasonCurrentError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2CurrentseasonSeasonCurrentError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2CurrentseasonSeasonCurrentErrorResponse : IErrorResponse<GolfV2CurrentseasonSeasonCurrentError>
{
    public static GolfV2CurrentseasonSeasonCurrentErrorResponse Instance { get; } = new();

    private GolfV2CurrentseasonSeasonCurrentErrorResponse()
    {
    }

    public Task<GolfV2CurrentseasonSeasonCurrentError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV2CurrentseasonSeasonCurrentError.Create(response, ct);
}
