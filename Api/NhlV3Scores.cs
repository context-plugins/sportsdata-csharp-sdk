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

public sealed class NhlV3Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NhlV3Scores(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Are Games In Progress
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresAreGamesInProgressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns &lt;code&gt;true&lt;/code&gt; if there is at least one game being played at the time of the request or &lt;code&gt;false&lt;/code&gt; if there are none.
    /// </remarks>
    public Task<bool> NhlV3ScoresAreGamesInProgress(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            NhlV3ScoresAreGamesInProgressErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Depth Charts - Goalies
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGoalieDepthChart"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresDepthChartsGoaliesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full list of NHL Goalies by Team organized into Depth Charts.
    /// </remarks>
    public Task<IReadOnlyList<TeamGoalieDepthChart>> NhlV3ScoresDepthChartsGoalies(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/GoalieDepthCharts"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGoalieDepthChart>>(),
            NhlV3ScoresDepthChartsGoaliesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game7"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresGamesByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the period scores and full-time score, delivered as the game ends.
    /// </remarks>
    public Task<IReadOnlyList<Game7>> NhlV3ScoresGamesByDateFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game7>>(),
            NhlV3ScoresGamesByDateFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game7"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresGamesByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes half and score info. Gameday info includes TV channel etc
    /// </remarks>
    public Task<IReadOnlyList<Game7>> NhlV3ScoresGamesByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game7>>(),
            NhlV3ScoresGamesByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games (Basic) - by Date [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresGamesBasicByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the period scores and final score, for simple applications.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic3>> NhlV3ScoresGamesBasicByDateFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/ScoresBasicFinal/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic3>>(),
            NhlV3ScoresGamesBasicByDateFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresGamesBasicByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint simply delivers period, clock, period score and total score live; no gameday info is included.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic3>> NhlV3ScoresGamesBasicByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic3>>(),
            NhlV3ScoresGamesBasicByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available.
    /// </remarks>
    public Task<IReadOnlyList<News1>> NhlV3ScoresNews(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/News"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News1>>(),
            NhlV3ScoresNewsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the news.  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available, called by date.
    /// </remarks>
    public Task<IReadOnlyList<News1>> NhlV3ScoresNewsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News1>>(),
            NhlV3ScoresNewsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresPlayerDetailsByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<Player3>> NhlV3ScoresPlayerDetailsByActive(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/Players"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player3>>(),
            NhlV3ScoresPlayerDetailsByActiveErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresPlayerDetailsByActive2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic3>> NhlV3ScoresPlayerDetailsByActive2(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/PlayersByActive"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic3>>(),
            NhlV3ScoresPlayerDetailsByActive2ErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresPlayerDetailsByFreeAgentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available free agents unattached to a team.
    /// </remarks>
    public Task<IReadOnlyList<Player3>> NhlV3ScoresPlayerDetailsByFreeAgents(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/FreeAgents"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player3>>(),
            NhlV3ScoresPlayerDetailsByFreeAgentsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresPlayerDetailsByFreeAgents2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available free agents unattached to a team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic3>> NhlV3ScoresPlayerDetailsByFreeAgents2(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/PlayersByFreeAgents"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic3>>(),
            NhlV3ScoresPlayerDetailsByFreeAgents2ErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Players Details - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team.  &lt;br&gt;Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresPlayersDetailsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all players on a given team.
    /// </remarks>
    public Task<IReadOnlyList<Player3>> NhlV3ScoresPlayersDetailsByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/Players/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player3>>(),
            NhlV3ScoresPlayersDetailsByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Players Profiles - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team.  &lt;br&gt;Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresPlayersProfilesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Roster information for a given team. Player profiles include basic biographical information, position, college, and current team (if attached to a team.) Specify a team tricode parameter to receive all players currently on that team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic3>> NhlV3ScoresPlayersProfilesByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/PlayersBasic/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic3>>(),
            NhlV3ScoresPlayersProfilesByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Referees
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Referee1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresRefereesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full list of NHL Referees.
    /// </remarks>
    public Task<IReadOnlyList<Referee1>> NhlV3ScoresReferees(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/Referees"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Referee1>>(),
            NhlV3ScoresRefereesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018PRE&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, &lt;code&gt;2018STAR&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game7"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), weather conditions, and broadcast information.
    /// </remarks>
    public Task<IReadOnlyList<Game7>> NhlV3ScoresSchedules(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/Games/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game7>>(),
            NhlV3ScoresSchedulesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018PRE&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, &lt;code&gt;2018STAR&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasic3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresSchedulesBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<IReadOnlyList<ScheduleBasic3>> NhlV3ScoresSchedulesBasic(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/SchedulesBasic/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasic3>>(),
            NhlV3ScoresSchedulesBasicErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Season"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<Season> NhlV3ScoresSeasonCurrent(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Season>(),
            NhlV3ScoresSeasonCurrentErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Stadium1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresStadiumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all stadiums in the league with capacity, surface, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<IReadOnlyList<Stadium1>> NhlV3ScoresStadiums(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/Stadiums"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Stadium1>>(),
            NhlV3ScoresStadiumsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.  &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Standing3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresStandingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Includes regular season standings in division and conference, from which postseason seeding can be derived.
    /// </remarks>
    public Task<IReadOnlyList<Standing3>> NhlV3ScoresStandings(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/Standings/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Standing3>>(),
            NhlV3ScoresStandingsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Game Logs - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Season to get games from. Example &lt;code&gt;2019POST&lt;/code&gt;, &lt;code&gt;2020&lt;/code&gt;</param>
    /// <param name="teamid">Unique ID of team.  Example &lt;code&gt; 8 &lt;/code&gt;</param>
    /// <param name="numberofgames">How many games to return. Example &lt;code&gt;all&lt;/code&gt;, &lt;code&gt;10&lt;/code&gt;, &lt;code&gt;25&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresTeamGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Game-by-game log of total team statistics for a given season, split up by game (not aggregated into season totals.)
    /// </remarks>
    public Task<IReadOnlyList<TeamGame3>> NhlV3ScoresTeamGameLogsBySeason(Format format,
        string season,
        string teamid,
        string numberofgames,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/TeamGameStatsBySeason/{season}/{teamid}/{numberofgames}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("teamid", teamid),
                new TemplateParam("numberofgames", numberofgames)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame3>>(),
            NhlV3ScoresTeamGameLogsBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresTeamGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for all games on a given date, both live and post-game.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame3>> NhlV3ScoresTeamGameStatsByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/TeamGameStatsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame3>>(),
            NhlV3ScoresTeamGameStatsByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresTeamProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<Team3>> NhlV3ScoresTeamProfilesAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/AllTeams"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team3>>(),
            NhlV3ScoresTeamProfilesAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Profiles - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresTeamProfilesByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the teams currently active in the league.
    /// </remarks>
    public Task<IReadOnlyList<Team3>> NhlV3ScoresTeamProfilesByActive(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/teams"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team3>>(),
            NhlV3ScoresTeamProfilesByActiveErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Profiles - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season and the season type. If no season type is provided, then the default is regular season.           &lt;br&gt;Examples: &lt;code&gt;2015REG&lt;/code&gt;, &lt;code&gt;2015PRE&lt;/code&gt;, &lt;code&gt;2015POST&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresTeamProfilesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the active teams for a given season.
    /// </remarks>
    public Task<IReadOnlyList<Team3>> NhlV3ScoresTeamProfilesBySeason(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/teams/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team3>>(),
            NhlV3ScoresTeamProfilesBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.  &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeason3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresTeamSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<IReadOnlyList<TeamSeason3>> NhlV3ScoresTeamSeasonStats(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeason3>>(),
            NhlV3ScoresTeamSeasonStatsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Transactions
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the news.  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Transaction"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3ScoresTransactionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Transactions, such as injuries and assignments and trades, are organized here by date.
    /// </remarks>
    public Task<IReadOnlyList<Transaction>> NhlV3ScoresTransactions(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/scores/{format}/TransactionsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Transaction>>(),
            NhlV3ScoresTransactionsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
