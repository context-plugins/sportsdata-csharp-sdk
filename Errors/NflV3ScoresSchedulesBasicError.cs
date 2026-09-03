using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ScoresSchedulesBasicError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ScoresSchedulesBasicError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ScoresSchedulesBasicError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ScoresSchedulesBasicError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ScoresSchedulesBasicError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ScoresSchedulesBasicErrorResponse : IErrorResponse<NflV3ScoresSchedulesBasicError>
{
    public static NflV3ScoresSchedulesBasicErrorResponse Instance { get; } = new();

    private NflV3ScoresSchedulesBasicErrorResponse()
    {
    }

    public Task<NflV3ScoresSchedulesBasicError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NflV3ScoresSchedulesBasicError.Create(response, ct);
}
