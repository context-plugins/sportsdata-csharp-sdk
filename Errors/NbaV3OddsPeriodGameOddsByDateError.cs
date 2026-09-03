using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NbaV3OddsPeriodGameOddsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NbaV3OddsPeriodGameOddsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NbaV3OddsPeriodGameOddsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NbaV3OddsPeriodGameOddsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NbaV3OddsPeriodGameOddsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NbaV3OddsPeriodGameOddsByDateErrorResponse : IErrorResponse<NbaV3OddsPeriodGameOddsByDateError>
{
    public static NbaV3OddsPeriodGameOddsByDateErrorResponse Instance { get; } = new();

    private NbaV3OddsPeriodGameOddsByDateErrorResponse()
    {
    }

    public Task<NbaV3OddsPeriodGameOddsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NbaV3OddsPeriodGameOddsByDateError.Create(response, ct);
}
