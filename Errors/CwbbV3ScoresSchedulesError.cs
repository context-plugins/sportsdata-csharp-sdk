using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CwbbV3ScoresSchedulesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CwbbV3ScoresSchedulesError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CwbbV3ScoresSchedulesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CwbbV3ScoresSchedulesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CwbbV3ScoresSchedulesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CwbbV3ScoresSchedulesErrorResponse : IErrorResponse<CwbbV3ScoresSchedulesError>
{
    public static CwbbV3ScoresSchedulesErrorResponse Instance { get; } = new();

    private CwbbV3ScoresSchedulesErrorResponse()
    {
    }

    public Task<CwbbV3ScoresSchedulesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CwbbV3ScoresSchedulesError.Create(response, ct);
}
