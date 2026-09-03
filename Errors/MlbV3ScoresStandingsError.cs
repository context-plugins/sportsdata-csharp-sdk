using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ScoresStandingsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ScoresStandingsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ScoresStandingsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ScoresStandingsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ScoresStandingsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ScoresStandingsErrorResponse : IErrorResponse<MlbV3ScoresStandingsError>
{
    public static MlbV3ScoresStandingsErrorResponse Instance { get; } = new();

    private MlbV3ScoresStandingsErrorResponse()
    {
    }

    public Task<MlbV3ScoresStandingsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ScoresStandingsError.Create(response, ct);
}
