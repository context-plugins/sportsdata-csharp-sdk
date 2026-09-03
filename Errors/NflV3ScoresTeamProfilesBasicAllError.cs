using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresTeamProfilesBasicAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresTeamProfilesBasicAllError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresTeamProfilesBasicAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresTeamProfilesBasicAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresTeamProfilesBasicAllError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresTeamProfilesBasicAllErrorResponse : IErrorResponse<NflV3ScoresTeamProfilesBasicAllError>
{
    public static NflV3ScoresTeamProfilesBasicAllErrorResponse Instance { get; } = new();

    private NflV3ScoresTeamProfilesBasicAllErrorResponse()
    {
    }

    public Task<NflV3ScoresTeamProfilesBasicAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresTeamProfilesBasicAllError.Create(response, ct);
}
