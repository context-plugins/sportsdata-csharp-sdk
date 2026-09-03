using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CfbV3OddsPeriodGameOddsByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CfbV3OddsPeriodGameOddsByWeekError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CfbV3OddsPeriodGameOddsByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CfbV3OddsPeriodGameOddsByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<CfbV3OddsPeriodGameOddsByWeekError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CfbV3OddsPeriodGameOddsByWeekErrorResponse : IErrorResponse<CfbV3OddsPeriodGameOddsByWeekError>
{
    public static CfbV3OddsPeriodGameOddsByWeekErrorResponse Instance { get; } = new();

    private CfbV3OddsPeriodGameOddsByWeekErrorResponse()
    {
    }

    public Task<CfbV3OddsPeriodGameOddsByWeekError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CfbV3OddsPeriodGameOddsByWeekError.Create(response, ct);
}
