using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2DriverDriverProfilesByDriverError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2DriverDriverProfilesByDriverError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2DriverDriverProfilesByDriverError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2DriverDriverProfilesByDriverError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2DriverDriverProfilesByDriverError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2DriverDriverProfilesByDriverErrorResponse : IErrorResponse<NascarV2DriverDriverProfilesByDriverError>
{
    public static NascarV2DriverDriverProfilesByDriverErrorResponse Instance { get; } = new();

    private NascarV2DriverDriverProfilesByDriverErrorResponse()
    {
    }

    public Task<NascarV2DriverDriverProfilesByDriverError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV2DriverDriverProfilesByDriverError.Create(response, ct);
}
