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

public sealed class CfbV3Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CfbV3Scores(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresAreGamesInProgressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns &lt;code&gt;true&lt;/code&gt; if there is at least one game being played at the time of the request or &lt;code&gt;false&lt;/code&gt; if there are none.
    /// </remarks>
    public Task<bool> CfbV3ScoresAreGamesInProgress(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            CfbV3ScoresAreGamesInProgressErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Conference Hierarchy
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Conference"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresConferenceHierarchyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all conferences and their associated teams. Standings can be found here for each conference.
    /// </remarks>
    public Task<IReadOnlyList<Conference>> CfbV3ScoresConferenceHierarchy(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/LeagueHierarchy"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Conference>>(),
            CfbV3ScoresConferenceHierarchyErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).           &lt;br&gt;Examples: &lt;code&gt;2016-SEP-01&lt;/code&gt;, &lt;code&gt;2017-SEP-10&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game8"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresGamesByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game for a given date. Live data includes down and distance, as well as game clock. Gameday info includes referee, weather, TV channel etc.
    /// </remarks>
    public Task<IReadOnlyList<Game8>> CfbV3ScoresGamesByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game8>>(),
            CfbV3ScoresGamesByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Week [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.           &lt;br&gt;Examples: &lt;code&gt;2015&lt;/code&gt;, &lt;code&gt;2016&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s).           &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, &lt;code&gt;3&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game8"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresGamesByWeekFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the quarter scores and full-time score, delivered as the game ends.
    /// </remarks>
    public Task<IReadOnlyList<Game8>> CfbV3ScoresGamesByWeekFinal(Format format,
        string season,
        string week,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/GamesByWeekFinal/{season}/{week}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game8>>(),
            CfbV3ScoresGamesByWeekFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Week [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.           &lt;br&gt;Examples: &lt;code&gt;2015&lt;/code&gt;, &lt;code&gt;2016&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s).           &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, &lt;code&gt;3&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game8"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresGamesByWeekLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game for a given gameweek. Live data includes down and distance, as well as game clock. Gameday info includes referee, weather, TV channel etc.
    /// </remarks>
    public Task<IReadOnlyList<Game8>> CfbV3ScoresGamesByWeekLiveFinal(Format format,
        string season,
        string week,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/GamesByWeek/{season}/{week}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game8>>(),
            CfbV3ScoresGamesByWeekLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).           &lt;br&gt;Examples: &lt;code&gt;2016-SEP-01&lt;/code&gt;, &lt;code&gt;2017-SEP-10&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresGamesBasicByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint simply delivers quarter, clock, and total score live; no down and distance and no gameday info such as weather.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic4>> CfbV3ScoresGamesBasicByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic4>>(),
            CfbV3ScoresGamesBasicByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games (Basic) - by Week [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.           &lt;br&gt;Examples: &lt;code&gt;2015&lt;/code&gt;, &lt;code&gt;2016&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s).           &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, &lt;code&gt;3&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresGamesBasicByWeekFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the quarter scores and final score, for simple applications, delivered as the game ends, called by week.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic4>> CfbV3ScoresGamesBasicByWeekFinal(Format format,
        string season,
        string week,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/ScoresBasicFinal/{season}/{week}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic4>>(),
            CfbV3ScoresGamesBasicByWeekFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games (Basic) by Date - [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the games.&lt;br&gt;Examples: &lt;code&gt;2021-SEP-12&lt;/code&gt;, &lt;code&gt;2021-NOV-28&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresGamesBasicByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the quarter scores and final score, for simple applications, delivered as the game ends, called by date.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic4>> CfbV3ScoresGamesBasicByDateFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/ScoresBasicFinal/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic4>>(),
            CfbV3ScoresGamesBasicByDateFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games by Date - [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).           &lt;br&gt;Examples: &lt;code&gt;2016-SEP-01&lt;/code&gt;, &lt;code&gt;2017-SEP-10&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game8"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresGamesByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the quarter scores and full-time score as the game ends.
    /// </remarks>
    public Task<IReadOnlyList<Game8>> CfbV3ScoresGamesByDateFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game8>>(),
            CfbV3ScoresGamesByDateFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresPlayerDetailsByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<Player4>> CfbV3ScoresPlayerDetailsByActive(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/Players"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player4>>(),
            CfbV3ScoresPlayerDetailsByActiveErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresPlayerDetailsByActive2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic4>> CfbV3ScoresPlayerDetailsByActive2(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/PlayersByActive"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic4>>(),
            CfbV3ScoresPlayerDetailsByActive2ErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured college football players, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<Player4>> CfbV3ScoresPlayerDetailsByInjured(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/InjuredPlayers"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player4>>(),
            CfbV3ScoresPlayerDetailsByInjuredErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team.           &lt;br&gt;Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresPlayerDetailsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available players by team.
    /// </remarks>
    public Task<IReadOnlyList<Player4>> CfbV3ScoresPlayerDetailsByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/Players/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player4>>(),
            CfbV3ScoresPlayerDetailsByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Profiles - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team.           &lt;br&gt;Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresPlayerProfilesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Roster information for a given team. Player profiles include basic biographical information, position, college, and current team (if attached to a team.) Specify a team tricode parameter to receive all players currently on that team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic4>> CfbV3ScoresPlayerProfilesByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/PlayersBasic/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic4>>(),
            CfbV3ScoresPlayerProfilesByTeamErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game8"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), weather conditions, and broadcast information.
    /// </remarks>
    public Task<IReadOnlyList<Game8>> CfbV3ScoresSchedules(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/Games/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game8>>(),
            CfbV3ScoresSchedulesErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasic4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresSchedulesBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<IReadOnlyList<ScheduleBasic4>> CfbV3ScoresSchedulesBasic(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/SchedulesBasic/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasic4>>(),
            CfbV3ScoresSchedulesBasicErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Season Current
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="int"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<int> CfbV3ScoresSeasonCurrent(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<int>(),
            CfbV3ScoresSeasonCurrentErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Season Current - Details
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Season2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresSeasonCurrentDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The current season year, its start and end years, season type, week etc.
    /// </remarks>
    public Task<Season2> CfbV3ScoresSeasonCurrentDetails(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/CurrentSeasonDetails"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Season2>(),
            CfbV3ScoresSeasonCurrentDetailsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Season Type - Current
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="string"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresSeasonTypeCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The current type of season (e.g. REG, POST for regular or playoff.)
    /// </remarks>
    public Task<string?> CfbV3ScoresSeasonTypeCurrent(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/CurrentSeasonType"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<string?>(),
            CfbV3ScoresSeasonTypeCurrentErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Stadium5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresStadiumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all stadiums in the league with capacity, surface, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<IReadOnlyList<Stadium5>> CfbV3ScoresStadiums(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/Stadiums"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Stadium5>>(),
            CfbV3ScoresStadiumsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Game Logs - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Season to get games from. Example &lt;code&gt;2019POST&lt;/code&gt;, &lt;code&gt;2020&lt;/code&gt;</param>
    /// <param name="teamid">Unique ID of team.  Example &lt;code&gt; 1 &lt;/code&gt;</param>
    /// <param name="numberofgames">How many games to return. Example &lt;code&gt;all&lt;/code&gt;, &lt;code&gt;10&lt;/code&gt;, &lt;code&gt;25&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresTeamGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Game by game log of total team statistics.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame4>> CfbV3ScoresTeamGameLogsBySeason(Format format,
        string season,
        string teamid,
        string numberofgames,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/TeamGameStatsBySeason/{season}/{teamid}/{numberofgames}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("teamid", teamid),
                new TemplateParam("numberofgames", numberofgames)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame4>>(),
            CfbV3ScoresTeamGameLogsBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Game Stats - by Week [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.           &lt;br&gt;Examples: &lt;code&gt;2015&lt;/code&gt;, &lt;code&gt;2016&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s).           &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, &lt;code&gt;3&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresTeamGameStatsByWeekLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a all teams' games in a given week, both live and post-game.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame4>> CfbV3ScoresTeamGameStatsByWeekLiveFinal(Format format,
        string season,
        string week,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/TeamGameStatsByWeek/{season}/{week}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame4>>(),
            CfbV3ScoresTeamGameStatsByWeekLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresTeamProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name, school and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<Team4>> CfbV3ScoresTeamProfilesAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/Teams"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team4>>(),
            CfbV3ScoresTeamProfilesAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Season Stats &amp; Standings
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2017&lt;/code&gt;, &lt;code&gt;2017POST&lt;/code&gt;, &lt;code&gt;2018&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeason4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresTeamSeasonStatsStandingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season. Also includes their standing information.
    /// </remarks>
    public Task<IReadOnlyList<TeamSeason4>> CfbV3ScoresTeamSeasonStatsStandings(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeason4>>(),
            CfbV3ScoresTeamSeasonStatsStandingsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Teams (Basic) - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamBasic1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresTeamsBasicAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The most basic top-line team information, such as team name and city, conference and division, stadium ID, coach info, and team colors. Returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<TeamBasic1>> CfbV3ScoresTeamsBasicAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/TeamsBasic"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamBasic1>>(),
            CfbV3ScoresTeamsBasicAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Week Current
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="int"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3ScoresWeekCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Number of the current week of the season. This value usually changes on Saturday into Sunday overnight, but in the rare case of a rescheduled or special game with a non-standard gameday this could change.
    /// </remarks>
    public Task<int?> CfbV3ScoresWeekCurrent(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/scores/{format}/CurrentWeek"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<int?>(),
            CfbV3ScoresWeekCurrentErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
