using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class SoccerV4OddsBettingMetadataError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private SoccerV4OddsBettingMetadataError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static SoccerV4OddsBettingMetadataError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static SoccerV4OddsBettingMetadataError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<SoccerV4OddsBettingMetadataError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class SoccerV4OddsBettingMetadataErrorResponse : IErrorResponse<SoccerV4OddsBettingMetadataError>
{
    public static SoccerV4OddsBettingMetadataErrorResponse Instance { get; } = new();

    private SoccerV4OddsBettingMetadataErrorResponse()
    {
    }

    public Task<SoccerV4OddsBettingMetadataError> Map(HttpResponseMessage response, CancellationToken ct) =>
        SoccerV4OddsBettingMetadataError.Create(response, ct);
}
