using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class MlbV3OddsPeriodGameOddsByDateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private MlbV3OddsPeriodGameOddsByDateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static MlbV3OddsPeriodGameOddsByDateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static MlbV3OddsPeriodGameOddsByDateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<MlbV3OddsPeriodGameOddsByDateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class MlbV3OddsPeriodGameOddsByDateErrorResponse : IErrorResponse<MlbV3OddsPeriodGameOddsByDateError>
{
    public static MlbV3OddsPeriodGameOddsByDateErrorResponse Instance { get; } = new();

    private MlbV3OddsPeriodGameOddsByDateErrorResponse()
    {
    }

    public Task<MlbV3OddsPeriodGameOddsByDateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        MlbV3OddsPeriodGameOddsByDateError.Create(response, ct);
}
