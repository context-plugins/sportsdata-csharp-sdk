using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3ScoresFighterProfilesAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3ScoresFighterProfilesAllError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3ScoresFighterProfilesAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3ScoresFighterProfilesAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3ScoresFighterProfilesAllError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3ScoresFighterProfilesAllErrorResponse : IErrorResponse<MmaV3ScoresFighterProfilesAllError>
{
    public static MmaV3ScoresFighterProfilesAllErrorResponse Instance { get; } = new();

    private MmaV3ScoresFighterProfilesAllErrorResponse()
    {
    }

    public Task<MmaV3ScoresFighterProfilesAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3ScoresFighterProfilesAllError.Create(response, ct);
}
