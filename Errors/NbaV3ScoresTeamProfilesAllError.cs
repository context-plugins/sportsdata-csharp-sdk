using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3ScoresTeamProfilesAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3ScoresTeamProfilesAllError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3ScoresTeamProfilesAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3ScoresTeamProfilesAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3ScoresTeamProfilesAllError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3ScoresTeamProfilesAllErrorResponse : IErrorResponse<NbaV3ScoresTeamProfilesAllError>
{
    public static NbaV3ScoresTeamProfilesAllErrorResponse Instance { get; } = new();

    private NbaV3ScoresTeamProfilesAllErrorResponse()
    {
    }

    public Task<NbaV3ScoresTeamProfilesAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3ScoresTeamProfilesAllError.Create(response, ct);
}
