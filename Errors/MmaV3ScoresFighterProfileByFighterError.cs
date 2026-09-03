using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MmaV3ScoresFighterProfileByFighterError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MmaV3ScoresFighterProfileByFighterError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MmaV3ScoresFighterProfileByFighterError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MmaV3ScoresFighterProfileByFighterError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MmaV3ScoresFighterProfileByFighterError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MmaV3ScoresFighterProfileByFighterErrorResponse : IErrorResponse<MmaV3ScoresFighterProfileByFighterError>
{
    public static MmaV3ScoresFighterProfileByFighterErrorResponse Instance { get; } = new();

    private MmaV3ScoresFighterProfileByFighterErrorResponse()
    {
    }

    public Task<MmaV3ScoresFighterProfileByFighterError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MmaV3ScoresFighterProfileByFighterError.Create(response, ct);
}
