using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3StatsTeamGameStatsByDateFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3StatsTeamGameStatsByDateFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3StatsTeamGameStatsByDateFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3StatsTeamGameStatsByDateFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3StatsTeamGameStatsByDateFinalError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3StatsTeamGameStatsByDateFinalErrorResponse : IErrorResponse<CbbV3StatsTeamGameStatsByDateFinalError>
{
    public static CbbV3StatsTeamGameStatsByDateFinalErrorResponse Instance { get; } = new();

    private CbbV3StatsTeamGameStatsByDateFinalErrorResponse()
    {
    }

    public Task<CbbV3StatsTeamGameStatsByDateFinalError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3StatsTeamGameStatsByDateFinalError.Create(response, ct);
}
