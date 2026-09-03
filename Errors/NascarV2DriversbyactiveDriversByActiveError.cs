using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2DriversbyactiveDriversByActiveError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2DriversbyactiveDriversByActiveError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2DriversbyactiveDriversByActiveError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2DriversbyactiveDriversByActiveError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2DriversbyactiveDriversByActiveError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2DriversbyactiveDriversByActiveErrorResponse : IErrorResponse<NascarV2DriversbyactiveDriversByActiveError>
{
    public static NascarV2DriversbyactiveDriversByActiveErrorResponse Instance { get; } = new();

    private NascarV2DriversbyactiveDriversByActiveErrorResponse()
    {
    }

    public Task<NascarV2DriversbyactiveDriversByActiveError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV2DriversbyactiveDriversByActiveError.Create(response, ct);
}
