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

public sealed class NhlV3Stats
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NhlV3Stats(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt; or &lt;code&gt;16905&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScore2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsBoxScoreFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<BoxScore2> NhlV3StatsBoxScoreFinal(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/BoxScoreFinal/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScore2>(),
            NhlV3StatsBoxScoreFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt; or &lt;code&gt;16905&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScore2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsBoxScoreLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<BoxScore2> NhlV3StatsBoxScoreLiveFinal(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/BoxScore/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScore2>(),
            NhlV3StatsBoxScoreLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2017-OCT-31&lt;/code&gt;, &lt;code&gt;2018-FEB-15&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsBoxScoresByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<IReadOnlyList<BoxScore2>> NhlV3StatsBoxScoresByDateFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/BoxScoresFinal/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore2>>(),
            NhlV3StatsBoxScoresByDateFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2017-OCT-31&lt;/code&gt;, &lt;code&gt;2018-FEB-15&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsBoxScoresByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<BoxScore2>> NhlV3StatsBoxScoresByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/BoxScores/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore2>>(),
            NhlV3StatsBoxScoresByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Box Scores Delta - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2017-OCT-31&lt;/code&gt;, &lt;code&gt;2018-FEB-15&lt;/code&gt;.</param>
    /// <param name="minutes">Only returns player statistics that have changed in the last X minutes.  You specify how many minutes in time to go back.  Valid entries are:  &lt;code&gt;1&lt;/code&gt; or &lt;code&gt;2&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsBoxScoresDeltaByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all box scores for a given date, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<BoxScore2>> NhlV3StatsBoxScoresDeltaByDate(Format format,
        string date,
        string minutes,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/BoxScoresDelta/{date}/{minutes}"),
            [new TemplateParam("format", format),
                new TemplateParam("date", date),
                new TemplateParam("minutes", minutes)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore2>>(),
            NhlV3StatsBoxScoresDeltaByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fantasy Points - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2017-OCT-31&lt;/code&gt;, &lt;code&gt;2018-FEB-15&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGame3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsFantasyPointsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Simple fantasy points awarded to each player who took part in a game on a given date.
    /// </remarks>
    public Task<IReadOnlyList<FantasyGame3>> NhlV3StatsFantasyPointsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/FantasyGameStatsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGame3>>(),
            NhlV3StatsFantasyPointsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Line Combinations - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.  &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamLine"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsLineCombinationsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The line combinations - groups of skaters that play together - ordered and given by season.
    /// </remarks>
    public Task<IReadOnlyList<TeamLine>> NhlV3StatsLineCombinationsBySeason(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/LinesBySeason/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamLine>>(),
            NhlV3StatsLineCombinationsBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Game Logs - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Season to get games from. Example &lt;code&gt;2019POST&lt;/code&gt;, &lt;code&gt;2020&lt;/code&gt;</param>
    /// <param name="playerid">Unique SportsDataIO Player ID. Example:&lt;code&gt;30000651&lt;/code&gt;.</param>
    /// <param name="numberofgames">How many games to return. Example &lt;code&gt;all&lt;/code&gt;, &lt;code&gt;10&lt;/code&gt;, &lt;code&gt;25&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsPlayerGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Specify a season, a player, and number of games (either an integer or &lt;code&gt;all&lt;/code&gt;) to see all of their box score logs. Refreshed after their most recent game is complete.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame3>> NhlV3StatsPlayerGameLogsBySeason(Format format,
        string season,
        string playerid,
        string numberofgames,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/PlayerGameStatsBySeason/{season}/{playerid}/{numberofgames}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("playerid", playerid),
                new TemplateParam("numberofgames", numberofgames)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame3>>(),
            NhlV3StatsPlayerGameLogsBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Game Stats - by Date [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2017-OCT-31&lt;/code&gt;, &lt;code&gt;2018-FEB-15&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsPlayerGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games on a given date after each game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame3>> NhlV3StatsPlayerGameStatsByDateFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/PlayerGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame3>>(),
            NhlV3StatsPlayerGameStatsByDateFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2017-OCT-31&lt;/code&gt;, &lt;code&gt;2018-FEB-15&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsPlayerGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given date, updated live as the game takes place.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame3>> NhlV3StatsPlayerGameStatsByDateLiveFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/PlayerGameStatsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame3>>(),
            NhlV3StatsPlayerGameStatsByDateLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.  &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeason4>> NhlV3StatsPlayerSeasonStats(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason4>>(),
            NhlV3StatsPlayerSeasonStatsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.  &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team.  &lt;br&gt;Examples: &lt;code&gt;SF&lt;/code&gt;, &lt;code&gt;NYY&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsPlayerSeasonStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for a given team's players in a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeason4>> NhlV3StatsPlayerSeasonStatsByTeam(Format format,
        string season,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason4>>(),
            NhlV3StatsPlayerSeasonStatsByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s).  &lt;br&gt;Examples: &lt;code&gt;2018-JAN-31&lt;/code&gt;, &lt;code&gt;2017-OCT-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsTeamGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a given team's game in a given week after the game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame3>> NhlV3StatsTeamGameStatsByDateFinal(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame3>>(),
            NhlV3StatsTeamGameStatsByDateFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Team Stats Allowed - by Position
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season.  &lt;br&gt;Examples: &lt;code&gt;2016&lt;/code&gt;, &lt;code&gt;2017&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeason3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3StatsTeamStatsAllowedByPositionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Aggregated season stats allowed by each team against a given position (e.g. C, LW.)
    /// </remarks>
    public Task<IReadOnlyList<TeamSeason3>> NhlV3StatsTeamStatsAllowedByPosition(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/stats/{format}/TeamStatsAllowedByPosition/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeason3>>(),
            NhlV3StatsTeamStatsAllowedByPositionErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
