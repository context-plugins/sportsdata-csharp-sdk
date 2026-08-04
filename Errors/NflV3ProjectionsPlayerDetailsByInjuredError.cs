using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Sportsdata.Core.ErrorResponse;
using Sportsdata.Core.Models;
using Sportsdata.Models;

namespace Sportsdata.Errors;

public sealed class NflV3ProjectionsPlayerDetailsByInjuredError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsPlayerDetailsByInjuredError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsPlayerDetailsByInjuredError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsPlayerDetailsByInjuredError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ProjectionsPlayerDetailsByInjuredError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ProjectionsPlayerDetailsByInjuredErrorResponse : IErrorResponse<NflV3ProjectionsPlayerDetailsByInjuredError>
{
    public static NflV3ProjectionsPlayerDetailsByInjuredErrorResponse Instance { get; } = new();

    private NflV3ProjectionsPlayerDetailsByInjuredErrorResponse()
    {
    }

    public Task<NflV3ProjectionsPlayerDetailsByInjuredError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ProjectionsPlayerDetailsByInjuredError.Create(response, ct);
}
