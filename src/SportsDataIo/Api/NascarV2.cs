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
using SportsDataIo.Requests.NascarV2;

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
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Driver"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2DriverDriverProfilesByDriverError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Driver Profiles - by Driver
    /// </remarks>
    public Task<Driver> NascarV2DriverDriverProfilesByDriver(NascarV2DriverDriverProfilesByDriverRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/driver/{driverid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("driverid", request.Driverid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Driver>(),
            NascarV2DriverDriverProfilesByDriverError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Driver Profiles - by Driver
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Driver"/> of <see cref="NascarV2DriverDriverProfilesByDriverError"/> instance.</returns>
    /// <remarks>
    /// Driver Profiles - by Driver
    /// </remarks>
    public Task<ApiResult<Driver, NascarV2DriverDriverProfilesByDriverError>> NascarV2DriverDriverProfilesByDriverAsResult(NascarV2DriverDriverProfilesByDriverRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/driver/{driverid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("driverid", request.Driverid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Driver>(),
            NascarV2DriverDriverProfilesByDriverError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Race Stats - by Race
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverRaceProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Projected Player Race Stats - by Race
    /// </remarks>
    public Task<IReadOnlyList<DriverRaceProjection>> NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRace(NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/DriverRaceProjections/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverRaceProjection>>(),
            NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Race Stats - by Race
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverRaceProjection"/> of <see cref="NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError"/> instance.</returns>
    /// <remarks>
    /// Projected Player Race Stats - by Race
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DriverRaceProjection>, NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError>> NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceAsResult(NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/DriverRaceProjections/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverRaceProjection>>(),
            NascarV2DriverraceprojectionsProjectedPlayerRaceStatsByRaceError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Driver Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Driver"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2DriversDriverProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Driver Profiles - All
    /// </remarks>
    public Task<IReadOnlyList<Driver>> NascarV2DriversDriverProfilesAll(NascarV2DriversDriverProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/drivers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Driver>>(),
            NascarV2DriversDriverProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Driver Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Driver"/> of <see cref="NascarV2DriversDriverProfilesAllError"/> instance.</returns>
    /// <remarks>
    /// Driver Profiles - All
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Driver>, NascarV2DriversDriverProfilesAllError>> NascarV2DriversDriverProfilesAllAsResult(NascarV2DriversDriverProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/drivers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Driver>>(),
            NascarV2DriversDriverProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Drivers - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2DriversbyactiveDriversByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Drivers - by Active
    /// </remarks>
    public Task<IReadOnlyList<DriverBasic>> NascarV2DriversbyactiveDriversByActive(NascarV2DriversbyactiveDriversByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/driversbyactive"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverBasic>>(),
            NascarV2DriversbyactiveDriversByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Drivers - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverBasic"/> of <see cref="NascarV2DriversbyactiveDriversByActiveError"/> instance.</returns>
    /// <remarks>
    /// Drivers - by Active
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DriverBasic>, NascarV2DriversbyactiveDriversByActiveError>> NascarV2DriversbyactiveDriversByActiveAsResult(NascarV2DriversbyactiveDriversByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/driversbyactive"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverBasic>>(),
            NascarV2DriversbyactiveDriversByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Entry List - by Race
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverRaceBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2EntrylistbyraceEntryListByRaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Entry List - by Race
    /// </remarks>
    public Task<IReadOnlyList<DriverRaceBasic>> NascarV2EntrylistbyraceEntryListByRace(NascarV2EntrylistbyraceEntryListByRaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/EntryListbyRace/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverRaceBasic>>(),
            NascarV2EntrylistbyraceEntryListByRaceError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Entry List - by Race
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DriverRaceBasic"/> of <see cref="NascarV2EntrylistbyraceEntryListByRaceError"/> instance.</returns>
    /// <remarks>
    /// Entry List - by Race
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DriverRaceBasic>, NascarV2EntrylistbyraceEntryListByRaceError>> NascarV2EntrylistbyraceEntryListByRaceAsResult(NascarV2EntrylistbyraceEntryListByRaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/EntryListbyRace/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DriverRaceBasic>>(),
            NascarV2EntrylistbyraceEntryListByRaceError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Race
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FantasyRace"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2FantasygamestatsbyraceFantasyPointsByRaceError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fantasy Points - by Race
    /// </remarks>
    public Task<FantasyRace> NascarV2FantasygamestatsbyraceFantasyPointsByRace(NascarV2FantasygamestatsbyraceFantasyPointsByRaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/FantasyGameStatsByRace/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyRace>(),
            NascarV2FantasygamestatsbyraceFantasyPointsByRaceError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Race
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FantasyRace"/> of <see cref="NascarV2FantasygamestatsbyraceFantasyPointsByRaceError"/> instance.</returns>
    /// <remarks>
    /// Fantasy Points - by Race
    /// </remarks>
    public Task<ApiResult<FantasyRace, NascarV2FantasygamestatsbyraceFantasyPointsByRaceError>> NascarV2FantasygamestatsbyraceFantasyPointsByRaceAsResult(NascarV2FantasygamestatsbyraceFantasyPointsByRaceRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/FantasyGameStatsByRace/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyRace>(),
            NascarV2FantasygamestatsbyraceFantasyPointsByRaceError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RaceResultBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2LeaderboardbasicLeaderboardBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard (Basic)
    /// </remarks>
    public Task<RaceResultBasic> NascarV2LeaderboardbasicLeaderboardBasic(NascarV2LeaderboardbasicLeaderboardBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/LeaderboardBasic/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResultBasic>(),
            NascarV2LeaderboardbasicLeaderboardBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RaceResultBasic"/> of <see cref="NascarV2LeaderboardbasicLeaderboardBasicError"/> instance.</returns>
    /// <remarks>
    /// Leaderboard (Basic)
    /// </remarks>
    public Task<ApiResult<RaceResultBasic, NascarV2LeaderboardbasicLeaderboardBasicError>> NascarV2LeaderboardbasicLeaderboardBasicAsResult(NascarV2LeaderboardbasicLeaderboardBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/LeaderboardBasic/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResultBasic>(),
            NascarV2LeaderboardbasicLeaderboardBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic) [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RaceResultBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard (Basic) [Final]
    /// </remarks>
    public Task<RaceResultBasic> NascarV2LeaderboardbasicfinalLeaderboardBasicFinal(NascarV2LeaderboardbasicfinalLeaderboardBasicFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/LeaderboardBasicFinal/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResultBasic>(),
            NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic) [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RaceResultBasic"/> of <see cref="NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError"/> instance.</returns>
    /// <remarks>
    /// Leaderboard (Basic) [Final]
    /// </remarks>
    public Task<ApiResult<RaceResultBasic, NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError>> NascarV2LeaderboardbasicfinalLeaderboardBasicFinalAsResult(NascarV2LeaderboardbasicfinalLeaderboardBasicFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/LeaderboardBasicFinal/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResultBasic>(),
            NascarV2LeaderboardbasicfinalLeaderboardBasicFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RaceResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2RaceresultLeaderboardLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard [Live &amp; Final]
    /// </remarks>
    public Task<RaceResult> NascarV2RaceresultLeaderboardLiveFinal(NascarV2RaceresultLeaderboardLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/raceresult/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResult>(),
            NascarV2RaceresultLeaderboardLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RaceResult"/> of <see cref="NascarV2RaceresultLeaderboardLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Leaderboard [Live &amp; Final]
    /// </remarks>
    public Task<ApiResult<RaceResult, NascarV2RaceresultLeaderboardLiveFinalError>> NascarV2RaceresultLeaderboardLiveFinalAsResult(NascarV2RaceresultLeaderboardLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/raceresult/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResult>(),
            NascarV2RaceresultLeaderboardLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="RaceResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2RaceresultfinalLeaderboardFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard [Final]
    /// </remarks>
    public Task<RaceResult> NascarV2RaceresultfinalLeaderboardFinal(NascarV2RaceresultfinalLeaderboardFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/raceresultfinal/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResult>(),
            NascarV2RaceresultfinalLeaderboardFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="RaceResult"/> of <see cref="NascarV2RaceresultfinalLeaderboardFinalError"/> instance.</returns>
    /// <remarks>
    /// Leaderboard [Final]
    /// </remarks>
    public Task<ApiResult<RaceResult, NascarV2RaceresultfinalLeaderboardFinalError>> NascarV2RaceresultfinalLeaderboardFinalAsResult(NascarV2RaceresultfinalLeaderboardFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/raceresultfinal/{raceid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("raceid", request.Raceid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<RaceResult>(),
            NascarV2RaceresultfinalLeaderboardFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Race"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2RacesSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedules
    /// </remarks>
    public Task<IReadOnlyList<Race>> NascarV2RacesSchedules(NascarV2RacesSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/races/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Race>>(),
            NascarV2RacesSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Race"/> of <see cref="NascarV2RacesSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Schedules
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Race>, NascarV2RacesSchedulesError>> NascarV2RacesSchedulesAsResult(NascarV2RacesSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/races/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Race>>(),
            NascarV2RacesSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Series
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SeriesNascarApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2SeriesSeriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Lists the different Series - the type of races administered by NASCAR - currently active.
    /// </remarks>
    public Task<IReadOnlyList<SeriesNascarApi>> NascarV2SeriesSeries(NascarV2SeriesSeriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/series"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SeriesNascarApi>>(),
            NascarV2SeriesSeriesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Series
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SeriesNascarApi"/> of <see cref="NascarV2SeriesSeriesError"/> instance.</returns>
    /// <remarks>
    /// Lists the different Series - the type of races administered by NASCAR - currently active.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SeriesNascarApi>, NascarV2SeriesSeriesError>> NascarV2SeriesSeriesAsResult(NascarV2SeriesSeriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/series"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SeriesNascarApi>>(),
            NascarV2SeriesSeriesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tracks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Tracks"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NascarV2TracksTracksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Tracks
    /// </remarks>
    public Task<IReadOnlyList<Tracks>> NascarV2TracksTracks(NascarV2TracksTracksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/nascar/v2/{format}/tracks/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Tracks>>(),
            NascarV2TracksTracksError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tracks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Tracks"/> of <see cref="NascarV2TracksTracksError"/> instance.</returns>
    /// <remarks>
    /// Tracks
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Tracks>, NascarV2TracksTracksError>> NascarV2TracksTracksAsResult(NascarV2TracksTracksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/nascar/v2/{format}/tracks/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Tracks>>(),
            NascarV2TracksTracksError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
