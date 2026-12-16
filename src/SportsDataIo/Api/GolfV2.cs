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
using SportsDataIo.Requests.GolfV2;

namespace SportsDataIo.Api;

public sealed class GolfV2
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GolfV2(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Courses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Courses"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2CoursesCoursesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Courses
    /// </remarks>
    public Task<IReadOnlyList<Courses>> GolfV2CoursesCourses(GolfV2CoursesCoursesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Courses"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Courses>>(),
            GolfV2CoursesCoursesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Courses
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Courses"/> of <see cref="GolfV2CoursesCoursesError"/> instance.</returns>
    /// <remarks>
    /// Courses
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Courses>, GolfV2CoursesCoursesError>> GolfV2CoursesCoursesAsResult(GolfV2CoursesCoursesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/Courses"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Courses>>(),
            GolfV2CoursesCoursesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SeasonGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2CurrentseasonSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Season Current
    /// </remarks>
    public Task<SeasonGolfApi> GolfV2CurrentseasonSeasonCurrent(GolfV2CurrentseasonSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SeasonGolfApi>(),
            GolfV2CurrentseasonSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SeasonGolfApi"/> of <see cref="GolfV2CurrentseasonSeasonCurrentError"/> instance.</returns>
    /// <remarks>
    /// Season Current
    /// </remarks>
    public Task<ApiResult<SeasonGolfApi, GolfV2CurrentseasonSeasonCurrentError>> GolfV2CurrentseasonSeasonCurrentAsResult(GolfV2CurrentseasonSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SeasonGolfApi>(),
            GolfV2CurrentseasonSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DfsSlateWithOwnershipProjectionGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<DfsSlateWithOwnershipProjectionGolfApi> GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlate(GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("slateId", request.SlateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjectionGolfApi>(),
            GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DfsSlateWithOwnershipProjectionGolfApi"/> of <see cref="GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError"/> instance.</returns>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<ApiResult<DfsSlateWithOwnershipProjectionGolfApi, GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError>> GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateAsResult(GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("slateId", request.SlateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjectionGolfApi>(),
            GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2DfsslatesbytournamentDfsSlatesByTournamentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// DFS Slates - by Tournament
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateGolfApi>> GolfV2DfsslatesbytournamentDfsSlatesByTournament(GolfV2DfsslatesbytournamentDfsSlatesByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/DfsSlatesByTournament/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateGolfApi>>(),
            GolfV2DfsslatesbytournamentDfsSlatesByTournamentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateGolfApi"/> of <see cref="GolfV2DfsslatesbytournamentDfsSlatesByTournamentError"/> instance.</returns>
    /// <remarks>
    /// DFS Slates - by Tournament
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateGolfApi>, GolfV2DfsslatesbytournamentDfsSlatesByTournamentError>> GolfV2DfsslatesbytournamentDfsSlatesByTournamentAsResult(GolfV2DfsslatesbytournamentDfsSlatesByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/DfsSlatesByTournament/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateGolfApi>>(),
            GolfV2DfsslatesbytournamentDfsSlatesByTournamentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FantasyTournament"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fantasy Points - by Tournament
    /// </remarks>
    public Task<FantasyTournament> GolfV2FantasygamestatsbytournamentFantasyPointsByTournament(GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/FantasyGameStatsByTournament/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyTournament>(),
            GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FantasyTournament"/> of <see cref="GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError"/> instance.</returns>
    /// <remarks>
    /// Fantasy Points - by Tournament
    /// </remarks>
    public Task<ApiResult<FantasyTournament, GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError>> GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentAsResult(GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/FantasyGameStatsByTournament/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyTournament>(),
            GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Leaderboard"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2LeaderboardLeaderboardLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard [Live &amp; Final]
    /// </remarks>
    public Task<Leaderboard> GolfV2LeaderboardLeaderboardLiveFinal(GolfV2LeaderboardLeaderboardLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Leaderboard/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Leaderboard>(),
            GolfV2LeaderboardLeaderboardLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Leaderboard"/> of <see cref="GolfV2LeaderboardLeaderboardLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Leaderboard [Live &amp; Final]
    /// </remarks>
    public Task<ApiResult<Leaderboard, GolfV2LeaderboardLeaderboardLiveFinalError>> GolfV2LeaderboardLeaderboardLiveFinalAsResult(GolfV2LeaderboardLeaderboardLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/Leaderboard/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Leaderboard>(),
            GolfV2LeaderboardLeaderboardLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LeaderboardBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2LeaderboardbasicLeaderboardBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard (Basic)
    /// </remarks>
    public Task<LeaderboardBasic> GolfV2LeaderboardbasicLeaderboardBasic(GolfV2LeaderboardbasicLeaderboardBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/LeaderboardBasic/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LeaderboardBasic>(),
            GolfV2LeaderboardbasicLeaderboardBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="LeaderboardBasic"/> of <see cref="GolfV2LeaderboardbasicLeaderboardBasicError"/> instance.</returns>
    /// <remarks>
    /// Leaderboard (Basic)
    /// </remarks>
    public Task<ApiResult<LeaderboardBasic, GolfV2LeaderboardbasicLeaderboardBasicError>> GolfV2LeaderboardbasicLeaderboardBasicAsResult(GolfV2LeaderboardbasicLeaderboardBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/LeaderboardBasic/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LeaderboardBasic>(),
            GolfV2LeaderboardbasicLeaderboardBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic) [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LeaderboardBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard (Basic) [Final]
    /// </remarks>
    public Task<LeaderboardBasic> GolfV2LeaderboardbasicfinalLeaderboardBasicFinal(GolfV2LeaderboardbasicfinalLeaderboardBasicFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/LeaderboardBasicFinal/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LeaderboardBasic>(),
            GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic) [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="LeaderboardBasic"/> of <see cref="GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError"/> instance.</returns>
    /// <remarks>
    /// Leaderboard (Basic) [Final]
    /// </remarks>
    public Task<ApiResult<LeaderboardBasic, GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError>> GolfV2LeaderboardbasicfinalLeaderboardBasicFinalAsResult(GolfV2LeaderboardbasicfinalLeaderboardBasicFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/LeaderboardBasicFinal/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LeaderboardBasic>(),
            GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Leaderboard"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2LeaderboardfinalLeaderboardFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard [Final]
    /// </remarks>
    public Task<Leaderboard> GolfV2LeaderboardfinalLeaderboardFinal(GolfV2LeaderboardfinalLeaderboardFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/LeaderboardFinal/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Leaderboard>(),
            GolfV2LeaderboardfinalLeaderboardFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Leaderboard"/> of <see cref="GolfV2LeaderboardfinalLeaderboardFinalError"/> instance.</returns>
    /// <remarks>
    /// Leaderboard [Final]
    /// </remarks>
    public Task<ApiResult<Leaderboard, GolfV2LeaderboardfinalLeaderboardFinalError>> GolfV2LeaderboardfinalLeaderboardFinalAsResult(GolfV2LeaderboardfinalLeaderboardFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/LeaderboardFinal/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Leaderboard>(),
            GolfV2LeaderboardfinalLeaderboardFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2NewsNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<NewsGolfApi>> GolfV2NewsNews(GolfV2NewsNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/News"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsGolfApi>>(),
            GolfV2NewsNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsGolfApi"/> of <see cref="GolfV2NewsNewsError"/> instance.</returns>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsGolfApi>, GolfV2NewsNewsError>> GolfV2NewsNewsAsResult(GolfV2NewsNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/News"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsGolfApi>>(),
            GolfV2NewsNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2NewsbydateNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<NewsGolfApi>> GolfV2NewsbydateNewsByDate(GolfV2NewsbydateNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsGolfApi>>(),
            GolfV2NewsbydateNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsGolfApi"/> of <see cref="GolfV2NewsbydateNewsByDateError"/> instance.</returns>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsGolfApi>, GolfV2NewsbydateNewsByDateError>> GolfV2NewsbydateNewsByDateAsResult(GolfV2NewsbydateNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsGolfApi>>(),
            GolfV2NewsbydateNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayerGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayerPlayerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player
    /// </remarks>
    public Task<PlayerGolfApi> GolfV2PlayerPlayer(GolfV2PlayerPlayerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Player/{playerid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("playerid", request.Playerid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayerGolfApi>(),
            GolfV2PlayerPlayerError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayerGolfApi"/> of <see cref="GolfV2PlayerPlayerError"/> instance.</returns>
    /// <remarks>
    /// Player
    /// </remarks>
    public Task<ApiResult<PlayerGolfApi, GolfV2PlayerPlayerError>> GolfV2PlayerPlayerAsResult(GolfV2PlayerPlayerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/Player/{playerid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("playerid", request.Playerid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayerGolfApi>(),
            GolfV2PlayerPlayerError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayersPlayerProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Profiles - All
    /// </remarks>
    public Task<IReadOnlyList<PlayerGolfApi>> GolfV2PlayersPlayerProfilesAll(GolfV2PlayersPlayerProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGolfApi>>(),
            GolfV2PlayersPlayerProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGolfApi"/> of <see cref="GolfV2PlayersPlayerProfilesAllError"/> instance.</returns>
    /// <remarks>
    /// Player Profiles - All
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGolfApi>, GolfV2PlayersPlayerProfilesAllError>> GolfV2PlayersPlayerProfilesAllAsResult(GolfV2PlayersPlayerProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGolfApi>>(),
            GolfV2PlayersPlayerProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayerseasonstatsPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Season Stats
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonGolfApi>> GolfV2PlayerseasonstatsPlayerSeasonStats(GolfV2PlayerseasonstatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonGolfApi>>(),
            GolfV2PlayerseasonstatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonGolfApi"/> of <see cref="GolfV2PlayerseasonstatsPlayerSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Player Season Stats
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonGolfApi>, GolfV2PlayerseasonstatsPlayerSeasonStatsError>> GolfV2PlayerseasonstatsPlayerSeasonStatsAsResult(GolfV2PlayerseasonstatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonGolfApi>>(),
            GolfV2PlayerseasonstatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Hole Scores - by Tournament [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Hole Scores - by Tournament [Live &amp; Final]
    /// </remarks>
    public Task<IReadOnlyList<PlayerTournamentBasic>> GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinal(GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/PlayerTournamentHoleScores/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentBasic>>(),
            GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Hole Scores - by Tournament [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentBasic"/> of <see cref="GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Player Hole Scores - by Tournament [Live &amp; Final]
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerTournamentBasic>, GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError>> GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalAsResult(GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/PlayerTournamentHoleScores/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentBasic>>(),
            GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Hole Scores - by Tournament [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Hole Scores - by Tournament [Final]
    /// </remarks>
    public Task<IReadOnlyList<PlayerTournamentBasic>> GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinal(GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/PlayerTournamentHoleScoresFinal/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentBasic>>(),
            GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Hole Scores - by Tournament [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentBasic"/> of <see cref="GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError"/> instance.</returns>
    /// <remarks>
    /// Player Hole Scores - by Tournament [Final]
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerTournamentBasic>, GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError>> GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalAsResult(GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/PlayerTournamentHoleScoresFinal/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentBasic>>(),
            GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Projected Stats - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Projected Stats - by Tournament
    /// </remarks>
    public Task<IReadOnlyList<PlayerTournamentProjection>> GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournament(GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/PlayerTournamentProjectionStats/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentProjection>>(),
            GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Projected Stats - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentProjection"/> of <see cref="GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError"/> instance.</returns>
    /// <remarks>
    /// Player Projected Stats - by Tournament
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerTournamentProjection>, GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError>> GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentAsResult(GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/PlayerTournamentProjectionStats/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentProjection>>(),
            GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scores - by Tournament [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentRound"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Scores - by Tournament [Live &amp; Final]
    /// </remarks>
    public Task<IReadOnlyList<TournamentRound>> GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinal(GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/PlayerTournamentRoundScores/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentRound>>(),
            GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scores - by Tournament [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentRound"/> of <see cref="GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Scores - by Tournament [Live &amp; Final]
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TournamentRound>, GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError>> GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalAsResult(GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/PlayerTournamentRoundScores/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentRound>>(),
            GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scores - by Tournament [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentRound"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Scores - by Tournament [Final]
    /// </remarks>
    public Task<IReadOnlyList<TournamentRound>> GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinal(GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/PlayerTournamentRoundScoresFinal/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentRound>>(),
            GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scores - by Tournament [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentRound"/> of <see cref="GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError"/> instance.</returns>
    /// <remarks>
    /// Scores - by Tournament [Final]
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TournamentRound>, GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError>> GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalAsResult(GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/PlayerTournamentRoundScoresFinal/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentRound>>(),
            GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rankings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2RankingsRankingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rankings
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonGolfApi>> GolfV2RankingsRankings(GolfV2RankingsRankingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Rankings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonGolfApi>>(),
            GolfV2RankingsRankingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rankings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonGolfApi"/> of <see cref="GolfV2RankingsRankingsError"/> instance.</returns>
    /// <remarks>
    /// Rankings
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonGolfApi>, GolfV2RankingsRankingsError>> GolfV2RankingsRankingsAsResult(GolfV2RankingsRankingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/Rankings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonGolfApi>>(),
            GolfV2RankingsRankingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedule - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2TournamentsScheduleBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedule - by Season
    /// </remarks>
    public Task<IReadOnlyList<TournamentGolfApi>> GolfV2TournamentsScheduleBySeason(GolfV2TournamentsScheduleBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Tournaments/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentGolfApi>>(),
            GolfV2TournamentsScheduleBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedule - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentGolfApi"/> of <see cref="GolfV2TournamentsScheduleBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Schedule - by Season
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TournamentGolfApi>, GolfV2TournamentsScheduleBySeasonError>> GolfV2TournamentsScheduleBySeasonAsResult(GolfV2TournamentsScheduleBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/Tournaments/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentGolfApi>>(),
            GolfV2TournamentsScheduleBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2TournamentsSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedules
    /// </remarks>
    public Task<IReadOnlyList<TournamentGolfApi>> GolfV2TournamentsSchedules(GolfV2TournamentsSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Tournaments"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentGolfApi>>(),
            GolfV2TournamentsSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentGolfApi"/> of <see cref="GolfV2TournamentsSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Schedules
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TournamentGolfApi>, GolfV2TournamentsSchedulesError>> GolfV2TournamentsSchedulesAsResult(GolfV2TournamentsSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/Tournaments"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentGolfApi>>(),
            GolfV2TournamentsSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjectionGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateWithOwnershipProjectionGolfApi>> GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcoming(GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjectionGolfApi>>(),
            GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjectionGolfApi"/> of <see cref="GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateWithOwnershipProjectionGolfApi>, GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError>> GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingAsResult(GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/golf/v2/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjectionGolfApi>>(),
            GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
