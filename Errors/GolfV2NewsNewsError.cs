using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2NewsNewsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2NewsNewsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2NewsNewsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2NewsNewsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2NewsNewsError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2NewsNewsErrorResponse : IErrorResponse<GolfV2NewsNewsError>
{
    public static GolfV2NewsNewsErrorResponse Instance { get; } = new();

    private GolfV2NewsNewsErrorResponse()
    {
    }

    public Task<GolfV2NewsNewsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV2NewsNewsError.Create(response, ct);
}
