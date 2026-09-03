using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ProjectionsProjectedPlayerGameStatsByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsProjectedPlayerGameStatsByTeamError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsProjectedPlayerGameStatsByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsProjectedPlayerGameStatsByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ProjectionsProjectedPlayerGameStatsByTeamError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ProjectionsProjectedPlayerGameStatsByTeamErrorResponse : IErrorResponse<NflV3ProjectionsProjectedPlayerGameStatsByTeamError>
{
    public static NflV3ProjectionsProjectedPlayerGameStatsByTeamErrorResponse Instance { get; } = new();

    private NflV3ProjectionsProjectedPlayerGameStatsByTeamErrorResponse()
    {
    }

    public Task<NflV3ProjectionsProjectedPlayerGameStatsByTeamError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3ProjectionsProjectedPlayerGameStatsByTeamError.Create(response, ct);
}
