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
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Season7"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2CurrentseasonSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Season Current
    /// </remarks>
    public Task<Season7> GolfV2CurrentseasonSeasonCurrent(GolfV2CurrentseasonSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Season7>(),
            GolfV2CurrentseasonSeasonCurrentError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DfsSlateWithOwnershipProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<DfsSlateWithOwnershipProjection> GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlate(GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("slateId", request.SlateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjection>(),
            GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlate2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2DfsslatesbytournamentDfsSlatesByTournamentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// DFS Slates - by Tournament
    /// </remarks>
    public Task<IReadOnlyList<DfsSlate2>> GolfV2DfsslatesbytournamentDfsSlatesByTournament(GolfV2DfsslatesbytournamentDfsSlatesByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/DfsSlatesByTournament/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlate2>>(),
            GolfV2DfsslatesbytournamentDfsSlatesByTournamentError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard (Basic) [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leaderboard [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2NewsNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<News2>> GolfV2NewsNews(GolfV2NewsNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/News"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News2>>(),
            GolfV2NewsNewsError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2NewsbydateNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<News2>> GolfV2NewsbydateNewsByDate(GolfV2NewsbydateNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News2>>(),
            GolfV2NewsbydateNewsByDateError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Player8"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayerPlayerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player
    /// </remarks>
    public Task<Player8> GolfV2PlayerPlayer(GolfV2PlayerPlayerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Player/{playerid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("playerid", request.Playerid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Player8>(),
            GolfV2PlayerPlayerError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player8"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayersPlayerProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Profiles - All
    /// </remarks>
    public Task<IReadOnlyList<Player8>> GolfV2PlayersPlayerProfilesAll(GolfV2PlayersPlayerProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player8>>(),
            GolfV2PlayersPlayerProfilesAllError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason9"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2PlayerseasonstatsPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Season Stats
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeason9>> GolfV2PlayerseasonstatsPlayerSeasonStats(GolfV2PlayerseasonstatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason9>>(),
            GolfV2PlayerseasonstatsPlayerSeasonStatsError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Hole Scores - by Tournament [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Hole Scores - by Tournament [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Projected Stats - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scores - by Tournament [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scores - by Tournament [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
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
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Rankings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason9"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2RankingsRankingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rankings
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeason9>> GolfV2RankingsRankings(GolfV2RankingsRankingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Rankings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason9>>(),
            GolfV2RankingsRankingsError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedule - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Tournament1"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2TournamentsScheduleBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedule - by Season
    /// </remarks>
    public Task<IReadOnlyList<Tournament1>> GolfV2TournamentsScheduleBySeason(GolfV2TournamentsScheduleBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Tournaments/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Tournament1>>(),
            GolfV2TournamentsScheduleBySeasonError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Tournament1"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2TournamentsSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedules
    /// </remarks>
    public Task<IReadOnlyList<Tournament1>> GolfV2TournamentsSchedules(GolfV2TournamentsSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/Tournaments"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Tournament1>>(),
            GolfV2TournamentsSchedulesError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateWithOwnershipProjection>> GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcoming(GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/golf/v2/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjection>>(),
            GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);
}
