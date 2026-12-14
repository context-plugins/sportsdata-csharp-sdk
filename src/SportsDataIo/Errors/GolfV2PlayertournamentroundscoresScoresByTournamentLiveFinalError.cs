using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value) =>
        _unauthorizedValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Unauthorized, TResult> onUnauthorized, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetUnauthorized(out var unauthorizedValue) => onUnauthorized(unauthorizedValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError)} holds no value.")
        };

    public void Match(Action<Unauthorized> onUnauthorized, Action<RawError> otherwise)
    {
        if (TryGetUnauthorized(out var unauthorizedValue)) onUnauthorized(unauthorizedValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError)} holds no value.");
    }

    private static Task<GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError> Response { get; } = new(
        Create);
}
