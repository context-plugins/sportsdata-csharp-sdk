using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2RankingsRankingsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2RankingsRankingsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2RankingsRankingsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2RankingsRankingsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2RankingsRankingsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2RankingsRankingsErrorResponse : IErrorResponse<GolfV2RankingsRankingsError>
{
    public static GolfV2RankingsRankingsErrorResponse Instance { get; } = new();

    private GolfV2RankingsRankingsErrorResponse()
    {
    }

    public Task<GolfV2RankingsRankingsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV2RankingsRankingsError.Create(response, ct);
}
