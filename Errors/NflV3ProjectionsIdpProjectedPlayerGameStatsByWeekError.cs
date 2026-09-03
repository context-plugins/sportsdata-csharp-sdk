using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekErrorResponse : IErrorResponse<NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError>
{
    public static NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekErrorResponse Instance { get; } = new();

    private NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekErrorResponse()
    {
    }

    public Task<NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError> Map(HttpResponseMessage response,
        CancellationToken ct) => NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError.Create(response, ct);
}
