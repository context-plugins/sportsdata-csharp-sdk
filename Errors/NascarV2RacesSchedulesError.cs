using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NascarV2RacesSchedulesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NascarV2RacesSchedulesError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NascarV2RacesSchedulesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NascarV2RacesSchedulesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NascarV2RacesSchedulesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NascarV2RacesSchedulesErrorResponse : IErrorResponse<NascarV2RacesSchedulesError>
{
    public static NascarV2RacesSchedulesErrorResponse Instance { get; } = new();

    private NascarV2RacesSchedulesErrorResponse()
    {
    }

    public Task<NascarV2RacesSchedulesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NascarV2RacesSchedulesError.Create(response, ct);
}
