using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresDepthChartsAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresDepthChartsAllError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresDepthChartsAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresDepthChartsAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresDepthChartsAllError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresDepthChartsAllErrorResponse : IErrorResponse<NflV3ScoresDepthChartsAllError>
{
    public static NflV3ScoresDepthChartsAllErrorResponse Instance { get; } = new();

    private NflV3ScoresDepthChartsAllErrorResponse()
    {
    }

    public Task<NflV3ScoresDepthChartsAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresDepthChartsAllError.Create(response, ct);
}
