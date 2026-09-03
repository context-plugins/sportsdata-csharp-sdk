using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3ScoresStandingsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3ScoresStandingsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3ScoresStandingsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3ScoresStandingsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3ScoresStandingsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3ScoresStandingsErrorResponse : IErrorResponse<NhlV3ScoresStandingsError>
{
    public static NhlV3ScoresStandingsErrorResponse Instance { get; } = new();

    private NhlV3ScoresStandingsErrorResponse()
    {
    }

    public Task<NhlV3ScoresStandingsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3ScoresStandingsError.Create(response, ct);
}
