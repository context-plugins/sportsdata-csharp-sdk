using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3StatsPlayerGameStatsDeltaError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3StatsPlayerGameStatsDeltaError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3StatsPlayerGameStatsDeltaError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3StatsPlayerGameStatsDeltaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3StatsPlayerGameStatsDeltaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3StatsPlayerGameStatsDeltaErrorResponse : IErrorResponse<NflV3StatsPlayerGameStatsDeltaError>
{
    public static NflV3StatsPlayerGameStatsDeltaErrorResponse Instance { get; } = new();

    private NflV3StatsPlayerGameStatsDeltaErrorResponse()
    {
    }

    public Task<NflV3StatsPlayerGameStatsDeltaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3StatsPlayerGameStatsDeltaError.Create(response, ct);
}
