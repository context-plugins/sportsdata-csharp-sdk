using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresTeamProfilesAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresTeamProfilesAllError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresTeamProfilesAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresTeamProfilesAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresTeamProfilesAllError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresTeamProfilesAllErrorResponse : IErrorResponse<NflV3ScoresTeamProfilesAllError>
{
    public static NflV3ScoresTeamProfilesAllErrorResponse Instance { get; } = new();

    private NflV3ScoresTeamProfilesAllErrorResponse()
    {
    }

    public Task<NflV3ScoresTeamProfilesAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresTeamProfilesAllError.Create(response, ct);
}
