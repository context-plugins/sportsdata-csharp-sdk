using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamErrorResponse : IErrorResponse<NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError>
{
    public static NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamErrorResponse Instance { get; } = new();

    private NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamErrorResponse()
    {
    }

    public Task<NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError> Map(HttpResponseMessage response,
        CancellationToken ct) => NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError.Create(response, ct);
}
