using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresSchedulesByTeamError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresSchedulesByTeamError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresSchedulesByTeamError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresSchedulesByTeamError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresSchedulesByTeamError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresSchedulesByTeamErrorResponse : IErrorResponse<CbbV3ScoresSchedulesByTeamError>
{
    public static CbbV3ScoresSchedulesByTeamErrorResponse Instance { get; } = new();

    private CbbV3ScoresSchedulesByTeamErrorResponse()
    {
    }

    public Task<CbbV3ScoresSchedulesByTeamError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresSchedulesByTeamError.Create(response, ct);
}
