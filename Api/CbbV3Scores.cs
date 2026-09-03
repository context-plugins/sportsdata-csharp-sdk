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

public sealed class CbbV3Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CbbV3Scores(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresAreGamesInProgressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns &lt;code&gt;true&lt;/code&gt; if there is at least one game being played at the time of the request or &lt;code&gt;false&lt;/code&gt; if there are none.
    /// </remarks>
    public Task<bool> CbbV3ScoresAreGamesInProgress(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            CbbV3ScoresAreGamesInProgressErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-FEB-27&lt;/code&gt;, &lt;code&gt;2017-DEC-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game9"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresGamesByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including half scores, delivered after the game ends.
    /// </remarks>
    public Task<IReadOnlyList<Game9>> CbbV3ScoresGamesByDateFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game9>>(),
            CbbV3ScoresGamesByDateFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-FEB-27&lt;/code&gt;, &lt;code&gt;2017-DEC-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game9"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresGamesByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes half and score info. Gameday info includes weather, TV channel etc
    /// </remarks>
    public Task<IReadOnlyList<Game9>> CbbV3ScoresGamesByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game9>>(),
            CbbV3ScoresGamesByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018PRE&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, &lt;code&gt;2018STAR&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game9"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresGamesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A full schedule of games for a given season.
    /// </remarks>
    public Task<IReadOnlyList<Game9>> CbbV3ScoresGamesBySeason(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/Games/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game9>>(),
            CbbV3ScoresGamesBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games - by Season [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018PRE&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, &lt;code&gt;2018STAR&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game9"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresGamesBySeasonFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including half scores, for all games of a given season, delivered after each game ends
    /// </remarks>
    public Task<IReadOnlyList<Game9>> CbbV3ScoresGamesBySeasonFinal(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/GamesFinal/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game9>>(),
            CbbV3ScoresGamesBySeasonFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Games (Basic) - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-FEB-27&lt;/code&gt;, &lt;code&gt;2017-DEC-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresGamesBasicByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the quarter scores and final score, for simple applications.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic5>> CbbV3ScoresGamesBasicByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic5>>(),
            CbbV3ScoresGamesBasicByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// League Hierarchy
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Conference1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresLeagueHierarchyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of conferences, their teams, and standings.
    /// </remarks>
    public Task<IReadOnlyList<Conference1>> CbbV3ScoresLeagueHierarchy(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/LeagueHierarchy"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Conference1>>(),
            CbbV3ScoresLeagueHierarchyErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresPlayerDetailsByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<Player5>> CbbV3ScoresPlayerDetailsByActive(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/Players"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player5>>(),
            CbbV3ScoresPlayerDetailsByActiveErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresPlayerDetailsByActive2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic5>> CbbV3ScoresPlayerDetailsByActive2(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/PlayersByActive"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic5>>(),
            CbbV3ScoresPlayerDetailsByActive2ErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured college basketball players, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<Player5>> CbbV3ScoresPlayerDetailsByInjured(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/InjuredPlayers"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player5>>(),
            CbbV3ScoresPlayerDetailsByInjuredErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team. &lt;br&gt;Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresPlayerDetailsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available players by team.
    /// </remarks>
    public Task<IReadOnlyList<Player5>> CbbV3ScoresPlayerDetailsByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/Players/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player5>>(),
            CbbV3ScoresPlayerDetailsByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Profiles - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team. &lt;br&gt;Examples: &lt;code&gt;SMU&lt;/code&gt;, &lt;code&gt;UCLA&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresPlayerProfilesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Roster information for a given team. Player profiles include basic biographical information, position, etc. Specify a team code parameter to receive all players currently on that team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic5>> CbbV3ScoresPlayerProfilesByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/PlayersBasic/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic5>>(),
            CbbV3ScoresPlayerProfilesByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Schedules - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018PRE&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, &lt;code&gt;2018STAR&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.</param>
    /// <param name="team">The abbreviation of the requested team. Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game9"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresSchedulesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all a team's games for a given season.
    /// </remarks>
    public Task<IReadOnlyList<Game9>> CbbV3ScoresSchedulesByTeam(Format format,
        string season,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/TeamSchedule/{season}/{team}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game9>>(),
            CbbV3ScoresSchedulesByTeamErrorResponse.Instance,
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasic5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresSchedulesBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<IReadOnlyList<ScheduleBasic5>> CbbV3ScoresSchedulesBasic(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/SchedulesBasic/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasic5>>(),
            CbbV3ScoresSchedulesBasicErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Season3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<Season3> CbbV3ScoresSeasonCurrent(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Season3>(),
            CbbV3ScoresSeasonCurrentErrorResponse.Instance,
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
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresStadiumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all stadiums in CBB with school, capacity, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<IReadOnlyList<Stadium1>> CbbV3ScoresStadiums(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/Stadiums"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Stadium1>>(),
            CbbV3ScoresStadiumsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Game Logs By Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Season to get games from. Example &lt;code&gt;2019POST&lt;/code&gt;, &lt;code&gt;2020&lt;/code&gt;</param>
    /// <param name="teamid">Unique ID of team.  Example &lt;code&gt; 1 &lt;/code&gt;</param>
    /// <param name="numberofgames">How many games to return. Example &lt;code&gt;all&lt;/code&gt;, &lt;code&gt;10&lt;/code&gt;, &lt;code&gt;25&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresTeamGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Game by game log of total team statistics.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame5>> CbbV3ScoresTeamGameLogsBySeason(Format format,
        string season,
        string teamid,
        string numberofgames,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/TeamGameStatsBySeason/{season}/{teamid}/{numberofgames}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("teamid", teamid),
                new TemplateParam("numberofgames", numberofgames)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame5>>(),
            CbbV3ScoresTeamGameLogsBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-FEB-27&lt;/code&gt;, &lt;code&gt;2017-DEC-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresTeamGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for teams playing on a given date, both live and post-game.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame5>> CbbV3ScoresTeamGameStatsByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/TeamGameStatsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame5>>(),
            CbbV3ScoresTeamGameStatsByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresTeamProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, school, conference, and colors. Also contains full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<Team5>> CbbV3ScoresTeamProfilesAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/teams"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team5>>(),
            CbbV3ScoresTeamProfilesAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeason5"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresTeamSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<IReadOnlyList<TeamSeason5>> CbbV3ScoresTeamSeasonStats(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeason5>>(),
            CbbV3ScoresTeamSeasonStatsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Teams (Basic) - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamBasic2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresTeamsBasicAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The most basic top-line team information, such as team name, school and city, conference and division, stadium ID, and team colors. Returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<TeamBasic2>> CbbV3ScoresTeamsBasicAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/TeamsBasic"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamBasic2>>(),
            CbbV3ScoresTeamsBasicAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Tournament Hierarchy
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Tournament"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CbbV3ScoresTournamentHierarchyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns tournament info and games associated with the NCAA Tournament for the given season.
    /// </remarks>
    public Task<Tournament> CbbV3ScoresTournamentHierarchy(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cbb/scores/{format}/Tournament/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Tournament>(),
            CbbV3ScoresTournamentHierarchyErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
