using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsDataIo.Core;
using SportsDataIo.Core.Authentication;
using SportsDataIo.Core.Exceptions;
using SportsDataIo.Core.Models;
using SportsDataIo.Core.Request;
using SportsDataIo.Core.Response;
using SportsDataIo.Errors;
using SportsDataIo.Models;
using SportsDataIo.Models.Enums;

namespace SportsDataIo.Api;

public sealed class NascarV2
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NascarV2(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Driver Profiles - by Driver
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="driverid">Unique FantasyData Driver ID. Example:&lt;code&gt;80000268&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Driver"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2DriverDriverProfilesByDriverError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Driver Profiles - by Driver
    /// </remarks>
    public Task<Driver> NascarV2DriverDriverProfilesByDriver(Format format,
        string driverid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/driver/{driverid}"),
            [new TemplateParam("format", format), new TemplateParam("driverid", driverid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Driver>(),
            NascarV2DriverDriverProfilesByDriverErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Projected Player Race Stats - by Race
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="raceid">Unique FantasyData Race ID. Example:&lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverRaceProjection"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Projected Player Race Stats - by Race
    /// </remarks>
    public Task<IReadOnlyList<DriverRaceProjection>> NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRace(Format format,
        string raceid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/DriverRaceProjections/{raceid}"),
            [new TemplateParam("format", format), new TemplateParam("raceid", raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverRaceProjection>>(),
            NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Driver Profiles - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Driver"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2DriversDriverProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Driver Profiles - All
    /// </remarks>
    public Task<IReadOnlyList<Driver>> NascarV2DriversDriverProfilesAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/drivers"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Driver>>(),
            NascarV2DriversDriverProfilesAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Drivers - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2DriversbyactiveDriversByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Drivers - by Active
    /// </remarks>
    public Task<IReadOnlyList<DriverBasic>> NascarV2DriversbyactiveDriversByActive(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/driversbyactive"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverBasic>>(),
            NascarV2DriversbyactiveDriversByActiveErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Entry List - by Race
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="raceid">Unique FantasyData Race ID. Example:&lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverRaceBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2EntrylistbyraceEntryListByRaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Entry List - by Race
    /// </remarks>
    public Task<IReadOnlyList<DriverRaceBasic>> NascarV2EntrylistbyraceEntryListByRace(Format format,
        string raceid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/EntryListbyRace/{raceid}"),
            [new TemplateParam("format", format), new TemplateParam("raceid", raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverRaceBasic>>(),
            NascarV2EntrylistbyraceEntryListByRaceErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fantasy Points - by Race
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="raceid">Unique FantasyData Race ID. Example:&lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FantasyRace"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2FantasygamestatsbyraceFantasyPointsByRaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fantasy Points - by Race
    /// </remarks>
    public Task<FantasyRace> NascarV2FantasygamestatsbyraceFantasyPointsByRace(Format format,
        string raceid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/FantasyGameStatsByRace/{raceid}"),
            [new TemplateParam("format", format), new TemplateParam("raceid", raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyRace>(),
            NascarV2FantasygamestatsbyraceFantasyPointsByRaceErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leaderboard (Basic)
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="raceid">Unique FantasyData Race ID. Example:&lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RaceResultBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2LeaderboardbasicLeaderboardBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard (Basic)
    /// </remarks>
    public Task<RaceResultBasic> NascarV2LeaderboardbasicLeaderboardBasic(Format format,
        string raceid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/LeaderboardBasic/{raceid}"),
            [new TemplateParam("format", format), new TemplateParam("raceid", raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResultBasic>(),
            NascarV2LeaderboardbasicLeaderboardBasicErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leaderboard (Basic) [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="raceid">Unique FantasyData Race ID. Example:&lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RaceResultBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard (Basic) [Final]
    /// </remarks>
    public Task<RaceResultBasic> NascarV2LeaderboardbasicfinalLeaderboardBasicFinal(Format format,
        string raceid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/LeaderboardBasicFinal/{raceid}"),
            [new TemplateParam("format", format), new TemplateParam("raceid", raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResultBasic>(),
            NascarV2LeaderboardbasicfinalLeaderboardBasicFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leaderboard [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="raceid">Unique FantasyData Race ID. Example:&lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RaceResult"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2RaceresultLeaderboardLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard [Live &amp; Final]
    /// </remarks>
    public Task<RaceResult> NascarV2RaceresultLeaderboardLiveFinal(Format format,
        string raceid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/raceresult/{raceid}"),
            [new TemplateParam("format", format), new TemplateParam("raceid", raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResult>(),
            NascarV2RaceresultLeaderboardLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leaderboard [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="raceid">Unique FantasyData Race ID. Example:&lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RaceResult"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2RaceresultfinalLeaderboardFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard [Final]
    /// </remarks>
    public Task<RaceResult> NascarV2RaceresultfinalLeaderboardFinal(Format format,
        string raceid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/raceresultfinal/{raceid}"),
            [new TemplateParam("format", format), new TemplateParam("raceid", raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResult>(),
            NascarV2RaceresultfinalLeaderboardFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season. &lt;br&gt;Examples: &lt;code&gt;2015&lt;/code&gt;, &lt;code&gt;2016&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Race"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2RacesSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedules
    /// </remarks>
    public Task<IReadOnlyList<Race>> NascarV2RacesSchedules(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/races/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Race>>(),
            NascarV2RacesSchedulesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Series
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Series1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2SeriesSeriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the different Series - the type of races administered by NASCAR - currently active.
    /// </remarks>
    public Task<IReadOnlyList<Series1>> NascarV2SeriesSeries(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/series"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Series1>>(),
            NascarV2SeriesSeriesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Tracks
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season. &lt;br&gt;Examples: &lt;code&gt;2015&lt;/code&gt;, &lt;code&gt;2016&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Tracks"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NascarV2TracksTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Tracks
    /// </remarks>
    public Task<IReadOnlyList<Tracks>> NascarV2TracksTracks(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/nascar/v2/{format}/tracks/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Tracks>>(),
            NascarV2TracksTracksErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
