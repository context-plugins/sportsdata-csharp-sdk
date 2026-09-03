using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2SeriesSeriesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2SeriesSeriesError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2SeriesSeriesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2SeriesSeriesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2SeriesSeriesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2SeriesSeriesErrorResponse : IErrorResponse<NascarV2SeriesSeriesError>
{
    public static NascarV2SeriesSeriesErrorResponse Instance { get; } = new();

    private NascarV2SeriesSeriesErrorResponse()
    {
    }

    public Task<NascarV2SeriesSeriesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV2SeriesSeriesError.Create(response, ct);
}
