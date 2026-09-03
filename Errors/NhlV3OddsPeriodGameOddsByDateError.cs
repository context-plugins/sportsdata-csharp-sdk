using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NhlV3OddsPeriodGameOddsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NhlV3OddsPeriodGameOddsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NhlV3OddsPeriodGameOddsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NhlV3OddsPeriodGameOddsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NhlV3OddsPeriodGameOddsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NhlV3OddsPeriodGameOddsByDateErrorResponse : IErrorResponse<NhlV3OddsPeriodGameOddsByDateError>
{
    public static NhlV3OddsPeriodGameOddsByDateErrorResponse Instance { get; } = new();

    private NhlV3OddsPeriodGameOddsByDateErrorResponse()
    {
    }

    public Task<NhlV3OddsPeriodGameOddsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        NhlV3OddsPeriodGameOddsByDateError.Create(response, ct);
}
