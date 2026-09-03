using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2DriversDriverProfilesAllError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2DriversDriverProfilesAllError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2DriversDriverProfilesAllError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2DriversDriverProfilesAllError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2DriversDriverProfilesAllError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2DriversDriverProfilesAllErrorResponse : IErrorResponse<NascarV2DriversDriverProfilesAllError>
{
    public static NascarV2DriversDriverProfilesAllErrorResponse Instance { get; } = new();

    private NascarV2DriversDriverProfilesAllErrorResponse()
    {
    }

    public Task<NascarV2DriversDriverProfilesAllError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV2DriversDriverProfilesAllError.Create(response, ct);
}
