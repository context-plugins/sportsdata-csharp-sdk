using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CbbV3ScoresTeamProfilesAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CbbV3ScoresTeamProfilesAllError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CbbV3ScoresTeamProfilesAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CbbV3ScoresTeamProfilesAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CbbV3ScoresTeamProfilesAllError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CbbV3ScoresTeamProfilesAllErrorResponse : IErrorResponse<CbbV3ScoresTeamProfilesAllError>
{
    public static CbbV3ScoresTeamProfilesAllErrorResponse Instance { get; } = new();

    private CbbV3ScoresTeamProfilesAllErrorResponse()
    {
    }

    public Task<CbbV3ScoresTeamProfilesAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CbbV3ScoresTeamProfilesAllError.Create(response, ct);
}
