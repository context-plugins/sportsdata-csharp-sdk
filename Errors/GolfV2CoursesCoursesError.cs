using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core.ErrorResponse;
using SportsDataIo.Core.Models;
using SportsDataIo.Models;

namespace SportsDataIo.Errors;

public sealed class GolfV2CoursesCoursesError : ApiError
{
    private readonly Optional<Unauthorized> _unauthorizedValue;

    private GolfV2CoursesCoursesError(Optional<Unauthorized> unauthorizedValue, Optional<RawError> fallback) : base(fallback)
    {
        _unauthorizedValue = unauthorizedValue;
    }

    private static GolfV2CoursesCoursesError AsUnauthorized(Unauthorized value) =>
        new(Optional<Unauthorized>.Some(value), default);

    private static GolfV2CoursesCoursesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetUnauthorized(out Unauthorized value) => _unauthorizedValue.TryGetValue(out value);

    internal static Task<GolfV2CoursesCoursesError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromJson<Unauthorized>(response, ct).As(AsUnauthorized),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class GolfV2CoursesCoursesErrorResponse : IErrorResponse<GolfV2CoursesCoursesError>
{
    public static GolfV2CoursesCoursesErrorResponse Instance { get; } = new();

    private GolfV2CoursesCoursesErrorResponse()
    {
    }

    public Task<GolfV2CoursesCoursesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        GolfV2CoursesCoursesError.Create(response, ct);
}
