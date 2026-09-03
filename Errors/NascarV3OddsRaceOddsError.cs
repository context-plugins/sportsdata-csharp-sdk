using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV3OddsRaceOddsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV3OddsRaceOddsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV3OddsRaceOddsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV3OddsRaceOddsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV3OddsRaceOddsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV3OddsRaceOddsErrorResponse : IErrorResponse<NascarV3OddsRaceOddsError>
{
    public static NascarV3OddsRaceOddsErrorResponse Instance { get; } = new();

    private NascarV3OddsRaceOddsErrorResponse()
    {
    }

    public Task<NascarV3OddsRaceOddsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV3OddsRaceOddsError.Create(response, ct);
}
