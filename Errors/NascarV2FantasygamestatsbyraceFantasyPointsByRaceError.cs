using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2FantasygamestatsbyraceFantasyPointsByRaceError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2FantasygamestatsbyraceFantasyPointsByRaceError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2FantasygamestatsbyraceFantasyPointsByRaceError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2FantasygamestatsbyraceFantasyPointsByRaceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2FantasygamestatsbyraceFantasyPointsByRaceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2FantasygamestatsbyraceFantasyPointsByRaceErrorResponse : IErrorResponse<NascarV2FantasygamestatsbyraceFantasyPointsByRaceError>
{
    public static NascarV2FantasygamestatsbyraceFantasyPointsByRaceErrorResponse Instance { get; } = new();

    private NascarV2FantasygamestatsbyraceFantasyPointsByRaceErrorResponse()
    {
    }

    public Task<NascarV2FantasygamestatsbyraceFantasyPointsByRaceError> Map(HttpResponseMessage response,
        CancellationToken ct) => NascarV2FantasygamestatsbyraceFantasyPointsByRaceError.Create(response, ct);
}
