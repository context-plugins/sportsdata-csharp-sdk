using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsDepthChartsError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsDepthChartsError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsDepthChartsError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsDepthChartsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ProjectionsDepthChartsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ProjectionsDepthChartsErrorResponse : IErrorResponse<MlbV3ProjectionsDepthChartsError>
{
    public static MlbV3ProjectionsDepthChartsErrorResponse Instance { get; } = new();

    private MlbV3ProjectionsDepthChartsErrorResponse()
    {
    }

    public Task<MlbV3ProjectionsDepthChartsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ProjectionsDepthChartsError.Create(response, ct);
}
