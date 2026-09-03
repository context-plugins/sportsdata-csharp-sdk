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
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Courses"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2CoursesCoursesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Courses
    /// </remarks>
    public Task<IReadOnlyList<Courses>> GolfV2CoursesCourses(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/Courses"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Courses>>(),
            GolfV2CoursesCoursesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Season Current
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Season7"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2CurrentseasonSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Season Current
    /// </remarks>
    public Task<Season7> GolfV2CurrentseasonSeasonCurrent(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/CurrentSeason"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Season7>(),
            GolfV2CurrentseasonSeasonCurrentErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="slateId">SlateID of the DFS Slate you wish to get ownership projections for. Will have an empty SlateOwnershipProjections if this slate was not projected</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DfsSlateWithOwnershipProjection"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<DfsSlateWithOwnershipProjection> GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlate(Format format,
        int slateId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", format), new TemplateParam("slateId", slateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjection>(),
            GolfV2DfsslateownershipprojectionsbyslateidDfsSlateOwnershipProjectionsBySlateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// DFS Slates - by Tournament
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlate2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2DfsslatesbytournamentDfsSlatesByTournamentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// DFS Slates - by Tournament
    /// </remarks>
    public Task<IReadOnlyList<DfsSlate2>> GolfV2DfsslatesbytournamentDfsSlatesByTournament(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/DfsSlatesByTournament/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlate2>>(),
            GolfV2DfsslatesbytournamentDfsSlatesByTournamentErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fantasy Points - by Tournament
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;78&lt;/code&gt;, &lt;code&gt;79&lt;/code&gt;, &lt;code&gt;80&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FantasyTournament"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Fantasy Points - by Tournament
    /// </remarks>
    public Task<FantasyTournament> GolfV2FantasygamestatsbytournamentFantasyPointsByTournament(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/FantasyGameStatsByTournament/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyTournament>(),
            GolfV2FantasygamestatsbytournamentFantasyPointsByTournamentErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leaderboard [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Leaderboard"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2LeaderboardLeaderboardLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard [Live &amp; Final]
    /// </remarks>
    public Task<Leaderboard> GolfV2LeaderboardLeaderboardLiveFinal(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/Leaderboard/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Leaderboard>(),
            GolfV2LeaderboardLeaderboardLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leaderboard (Basic)
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LeaderboardBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2LeaderboardbasicLeaderboardBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard (Basic)
    /// </remarks>
    public Task<LeaderboardBasic> GolfV2LeaderboardbasicLeaderboardBasic(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/LeaderboardBasic/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LeaderboardBasic>(),
            GolfV2LeaderboardbasicLeaderboardBasicErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leaderboard (Basic) [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="LeaderboardBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2LeaderboardbasicfinalLeaderboardBasicFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard (Basic) [Final]
    /// </remarks>
    public Task<LeaderboardBasic> GolfV2LeaderboardbasicfinalLeaderboardBasicFinal(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/LeaderboardBasicFinal/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<LeaderboardBasic>(),
            GolfV2LeaderboardbasicfinalLeaderboardBasicFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leaderboard [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Leaderboard"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2LeaderboardfinalLeaderboardFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Leaderboard [Final]
    /// </remarks>
    public Task<Leaderboard> GolfV2LeaderboardfinalLeaderboardFinal(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/LeaderboardFinal/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Leaderboard>(),
            GolfV2LeaderboardfinalLeaderboardFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2NewsNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<News2>> GolfV2NewsNews(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/News"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News2>>(),
            GolfV2NewsNewsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2015-JUL-31&lt;/code&gt;, &lt;code&gt;2015-SEP-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2NewsbydateNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<News2>> GolfV2NewsbydateNewsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News2>>(),
            GolfV2NewsbydateNewsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="playerid">Unique FantasyData Player ID. Example:&lt;code&gt;40000019&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Player8"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2PlayerPlayerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player
    /// </remarks>
    public Task<Player8> GolfV2PlayerPlayer(Format format,
        string playerid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/Player/{playerid}"),
            [new TemplateParam("format", format), new TemplateParam("playerid", playerid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Player8>(),
            GolfV2PlayerPlayerErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Profiles - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player8"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2PlayersPlayerProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Profiles - All
    /// </remarks>
    public Task<IReadOnlyList<Player8>> GolfV2PlayersPlayerProfilesAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/Players"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player8>>(),
            GolfV2PlayersPlayerProfilesAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season. &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason9"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2PlayerseasonstatsPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Season Stats
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeason9>> GolfV2PlayerseasonstatsPlayerSeasonStats(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason9>>(),
            GolfV2PlayerseasonstatsPlayerSeasonStatsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Hole Scores - by Tournament [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Hole Scores - by Tournament [Live &amp; Final]
    /// </remarks>
    public Task<IReadOnlyList<PlayerTournamentBasic>> GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinal(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/PlayerTournamentHoleScores/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentBasic>>(),
            GolfV2PlayertournamentholescoresPlayerHoleScoresByTournamentLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Hole Scores - by Tournament [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Hole Scores - by Tournament [Final]
    /// </remarks>
    public Task<IReadOnlyList<PlayerTournamentBasic>> GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinal(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/PlayerTournamentHoleScoresFinal/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentBasic>>(),
            GolfV2PlayertournamentholescoresfinalPlayerHoleScoresByTournamentFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Projected Stats - by Tournament
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;78&lt;/code&gt;, &lt;code&gt;79&lt;/code&gt;, &lt;code&gt;80&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerTournamentProjection"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player Projected Stats - by Tournament
    /// </remarks>
    public Task<IReadOnlyList<PlayerTournamentProjection>> GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournament(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/PlayerTournamentProjectionStats/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerTournamentProjection>>(),
            GolfV2PlayertournamentprojectionstatsPlayerProjectedStatsByTournamentErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Scores - by Tournament [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentRound"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Scores - by Tournament [Live &amp; Final]
    /// </remarks>
    public Task<IReadOnlyList<TournamentRound>> GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinal(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/PlayerTournamentRoundScores/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentRound>>(),
            GolfV2PlayertournamentroundscoresScoresByTournamentLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Scores - by Tournament [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="tournamentid">The TournamentID of a tournament.  TournamentIDs can be found in the Tournaments API.  Valid entries are &lt;code&gt;58&lt;/code&gt;, &lt;code&gt;61&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TournamentRound"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Scores - by Tournament [Final]
    /// </remarks>
    public Task<IReadOnlyList<TournamentRound>> GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinal(Format format,
        string tournamentid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/PlayerTournamentRoundScoresFinal/{tournamentid}"),
            [new TemplateParam("format", format), new TemplateParam("tournamentid", tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TournamentRound>>(),
            GolfV2PlayertournamentroundscoresfinalScoresByTournamentFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Rankings
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season. &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason9"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2RankingsRankingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Rankings
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeason9>> GolfV2RankingsRankings(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/Rankings/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason9>>(),
            GolfV2RankingsRankingsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Schedule - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season. &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Tournament1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2TournamentsScheduleBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedule - by Season
    /// </remarks>
    public Task<IReadOnlyList<Tournament1>> GolfV2TournamentsScheduleBySeason(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/Tournaments/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Tournament1>>(),
            GolfV2TournamentsScheduleBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Tournament1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2TournamentsSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Schedules
    /// </remarks>
    public Task<IReadOnlyList<Tournament1>> GolfV2TournamentsSchedules(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/Tournaments"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Tournament1>>(),
            GolfV2TournamentsSchedulesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjection"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateWithOwnershipProjection>> GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcoming(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/golf/v2/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjection>>(),
            GolfV2UpcomingdfsslateownershipprojectionsDfsSlateOwnershipProjectionsUpcomingErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
