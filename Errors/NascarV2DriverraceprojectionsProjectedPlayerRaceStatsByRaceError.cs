using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceErrorResponse : IErrorResponse<NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError>
{
    public static NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceErrorResponse Instance { get; } = new();

    private NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceErrorResponse()
    {
    }

    public Task<NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError.Create(response, ct);
}
