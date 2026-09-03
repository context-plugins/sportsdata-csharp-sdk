using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2PlayersPlayerProfilesAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2PlayersPlayerProfilesAllError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2PlayersPlayerProfilesAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2PlayersPlayerProfilesAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2PlayersPlayerProfilesAllError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2PlayersPlayerProfilesAllErrorResponse : IErrorResponse<GolfV2PlayersPlayerProfilesAllError>
{
    public static GolfV2PlayersPlayerProfilesAllErrorResponse Instance { get; } = new();

    private GolfV2PlayersPlayerProfilesAllErrorResponse()
    {
    }

    public Task<GolfV2PlayersPlayerProfilesAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV2PlayersPlayerProfilesAllError.Create(response, ct);
}
