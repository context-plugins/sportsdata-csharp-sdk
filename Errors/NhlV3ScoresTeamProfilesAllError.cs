using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresTeamProfilesAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresTeamProfilesAllError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresTeamProfilesAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresTeamProfilesAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresTeamProfilesAllError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresTeamProfilesAllErrorResponse : IErrorResponse<NhlV3ScoresTeamProfilesAllError>
{
    public static NhlV3ScoresTeamProfilesAllErrorResponse Instance { get; } = new();

    private NhlV3ScoresTeamProfilesAllErrorResponse()
    {
    }

    public Task<NhlV3ScoresTeamProfilesAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresTeamProfilesAllError.Create(response, ct);
}
