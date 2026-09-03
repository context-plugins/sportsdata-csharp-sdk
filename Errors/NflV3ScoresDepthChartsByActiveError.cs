using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresDepthChartsByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresDepthChartsByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresDepthChartsByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresDepthChartsByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresDepthChartsByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresDepthChartsByActiveErrorResponse : IErrorResponse<NflV3ScoresDepthChartsByActiveError>
{
    public static NflV3ScoresDepthChartsByActiveErrorResponse Instance { get; } = new();

    private NflV3ScoresDepthChartsByActiveErrorResponse()
    {
    }

    public Task<NflV3ScoresDepthChartsByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresDepthChartsByActiveError.Create(response, ct);
}
