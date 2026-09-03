using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class WnbaV3ScoresTeamProfilesAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private WnbaV3ScoresTeamProfilesAllError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static WnbaV3ScoresTeamProfilesAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static WnbaV3ScoresTeamProfilesAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<WnbaV3ScoresTeamProfilesAllError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class WnbaV3ScoresTeamProfilesAllErrorResponse : IErrorResponse<WnbaV3ScoresTeamProfilesAllError>
{
    public static WnbaV3ScoresTeamProfilesAllErrorResponse Instance { get; } = new();

    private WnbaV3ScoresTeamProfilesAllErrorResponse()
    {
    }

    public Task<WnbaV3ScoresTeamProfilesAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        WnbaV3ScoresTeamProfilesAllError.Create(response, ct);
}
