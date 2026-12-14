using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class CwbbV3ScoresAreAnyGamesInProgressError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private CwbbV3ScoresAreAnyGamesInProgressError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static CwbbV3ScoresAreAnyGamesInProgressError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static CwbbV3ScoresAreAnyGamesInProgressError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value) =>
        _unauthorizedValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Unauthorized, TResult> onUnauthorized, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetUnauthorized(out var unauthorizedValue) => onUnauthorized(unauthorizedValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(CwbbV3ScoresAreAnyGamesInProgressError)} holds no value.")
        };

    public void Match(Action<Unauthorized> onUnauthorized, Action<RawError> otherwise)
    {
        if (TryGetUnauthorized(out var unauthorizedValue)) onUnauthorized(unauthorizedValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CwbbV3ScoresAreAnyGamesInProgressError)} holds no value.");
    }

    private static Task<CwbbV3ScoresAreAnyGamesInProgressError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CwbbV3ScoresAreAnyGamesInProgressError> Response { get; } = new(Create);
}
