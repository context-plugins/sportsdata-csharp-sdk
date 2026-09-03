using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3ProjectionsPlayerDetailsByInjuredError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3ProjectionsPlayerDetailsByInjuredError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3ProjectionsPlayerDetailsByInjuredError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3ProjectionsPlayerDetailsByInjuredError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3ProjectionsPlayerDetailsByInjuredError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3ProjectionsPlayerDetailsByInjuredErrorResponse : IErrorResponse<MlbV3ProjectionsPlayerDetailsByInjuredError>
{
    public static MlbV3ProjectionsPlayerDetailsByInjuredErrorResponse Instance { get; } = new();

    private MlbV3ProjectionsPlayerDetailsByInjuredErrorResponse()
    {
    }

    public Task<MlbV3ProjectionsPlayerDetailsByInjuredError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3ProjectionsPlayerDetailsByInjuredError.Create(response, ct);
}
