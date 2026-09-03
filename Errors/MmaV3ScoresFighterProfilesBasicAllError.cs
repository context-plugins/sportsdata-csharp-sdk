using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3ScoresFighterProfilesBasicAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3ScoresFighterProfilesBasicAllError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3ScoresFighterProfilesBasicAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3ScoresFighterProfilesBasicAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3ScoresFighterProfilesBasicAllError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3ScoresFighterProfilesBasicAllErrorResponse : IErrorResponse<MmaV3ScoresFighterProfilesBasicAllError>
{
    public static MmaV3ScoresFighterProfilesBasicAllErrorResponse Instance { get; } = new();

    private MmaV3ScoresFighterProfilesBasicAllErrorResponse()
    {
    }

    public Task<MmaV3ScoresFighterProfilesBasicAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3ScoresFighterProfilesBasicAllError.Create(response, ct);
}
