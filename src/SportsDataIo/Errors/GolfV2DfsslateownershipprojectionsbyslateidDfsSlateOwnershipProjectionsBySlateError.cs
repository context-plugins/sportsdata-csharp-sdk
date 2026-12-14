using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError(Optional<Unauthorized> unauthorizedValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized([NotNullWhen(true)] out Unauthorized? value) =>
        _unauthorizedValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Unauthorized, TResult> onUnauthorized, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetUnauthorized(out var unauthorizedValue) => onUnauthorized(unauthorizedValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError)} holds no value.")
        };

    public void Match(Action<Unauthorized> onUnauthorized, Action<RawError> otherwise)
    {
        if (TryGetUnauthorized(out var unauthorizedValue)) onUnauthorized(unauthorizedValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError)} holds no value.");
    }

    private static Task<GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 => response.Json<Unauthorized>().As(AsUnauthorized),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError> Response { get; } = new(
        Create);
}
