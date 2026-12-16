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
using SportsDataIo.Requests.NhlV3Stats;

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
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScoreNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsBoxScoreFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<BoxScoreNhlApi> NhlV3StatsBoxScoreFinal(NhlV3StatsBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/BoxScoreFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreNhlApi>(),
            NhlV3StatsBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScoreNhlApi"/> of <see cref="NhlV3StatsBoxScoreFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<BoxScoreNhlApi, NhlV3StatsBoxScoreFinalError>> NhlV3StatsBoxScoreFinalAsResult(NhlV3StatsBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/BoxScoreFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreNhlApi>(),
            NhlV3StatsBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScoreNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsBoxScoreLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<BoxScoreNhlApi> NhlV3StatsBoxScoreLiveFinal(NhlV3StatsBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/BoxScore/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreNhlApi>(),
            NhlV3StatsBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScoreNhlApi"/> of <see cref="NhlV3StatsBoxScoreLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<ApiResult<BoxScoreNhlApi, NhlV3StatsBoxScoreLiveFinalError>> NhlV3StatsBoxScoreLiveFinalAsResult(NhlV3StatsBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/BoxScore/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreNhlApi>(),
            NhlV3StatsBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsBoxScoresByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreNhlApi>> NhlV3StatsBoxScoresByDateFinal(NhlV3StatsBoxScoresByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/BoxScoresFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreNhlApi>>(),
            NhlV3StatsBoxScoresByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreNhlApi"/> of <see cref="NhlV3StatsBoxScoresByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreNhlApi>, NhlV3StatsBoxScoresByDateFinalError>> NhlV3StatsBoxScoresByDateFinalAsResult(NhlV3StatsBoxScoresByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/BoxScoresFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreNhlApi>>(),
            NhlV3StatsBoxScoresByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsBoxScoresByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreNhlApi>> NhlV3StatsBoxScoresByDateLiveFinal(NhlV3StatsBoxScoresByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/BoxScores/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreNhlApi>>(),
            NhlV3StatsBoxScoresByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreNhlApi"/> of <see cref="NhlV3StatsBoxScoresByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreNhlApi>, NhlV3StatsBoxScoresByDateLiveFinalError>> NhlV3StatsBoxScoresByDateLiveFinalAsResult(NhlV3StatsBoxScoresByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/BoxScores/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreNhlApi>>(),
            NhlV3StatsBoxScoresByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Delta - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsBoxScoresDeltaByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all box scores for a given date, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreNhlApi>> NhlV3StatsBoxScoresDeltaByDate(NhlV3StatsBoxScoresDeltaByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/BoxScoresDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreNhlApi>>(),
            NhlV3StatsBoxScoresDeltaByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Delta - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreNhlApi"/> of <see cref="NhlV3StatsBoxScoresDeltaByDateError"/> instance.</returns>
    /// <remarks>
    /// This method returns all box scores for a given date, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreNhlApi>, NhlV3StatsBoxScoresDeltaByDateError>> NhlV3StatsBoxScoresDeltaByDateAsResult(NhlV3StatsBoxScoresDeltaByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/BoxScoresDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreNhlApi>>(),
            NhlV3StatsBoxScoresDeltaByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsFantasyPointsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Simple fantasy points awarded to each player who took part in a game on a given date.
    /// </remarks>
    public Task<IReadOnlyList<FantasyGameNhlApi>> NhlV3StatsFantasyPointsByDate(NhlV3StatsFantasyPointsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/FantasyGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGameNhlApi>>(),
            NhlV3StatsFantasyPointsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGameNhlApi"/> of <see cref="NhlV3StatsFantasyPointsByDateError"/> instance.</returns>
    /// <remarks>
    /// Simple fantasy points awarded to each player who took part in a game on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FantasyGameNhlApi>, NhlV3StatsFantasyPointsByDateError>> NhlV3StatsFantasyPointsByDateAsResult(NhlV3StatsFantasyPointsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/FantasyGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGameNhlApi>>(),
            NhlV3StatsFantasyPointsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Line Combinations - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamLine"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsLineCombinationsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The line combinations - groups of skaters that play together - ordered and given by season.
    /// </remarks>
    public Task<IReadOnlyList<TeamLine>> NhlV3StatsLineCombinationsBySeason(NhlV3StatsLineCombinationsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/LinesBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamLine>>(),
            NhlV3StatsLineCombinationsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Line Combinations - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamLine"/> of <see cref="NhlV3StatsLineCombinationsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// The line combinations - groups of skaters that play together - ordered and given by season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamLine>, NhlV3StatsLineCombinationsBySeasonError>> NhlV3StatsLineCombinationsBySeasonAsResult(NhlV3StatsLineCombinationsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/LinesBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamLine>>(),
            NhlV3StatsLineCombinationsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsPlayerGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Specify a season, a player, and number of games (either an integer or &lt;code&gt;all&lt;/code&gt;) to see all of their box score logs. Refreshed after their most recent game is complete.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameNhlApi>> NhlV3StatsPlayerGameLogsBySeason(NhlV3StatsPlayerGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/PlayerGameStatsBySeason/{season}/{playerid}/{numberofgames}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("playerid", request.Playerid),
                new TemplateParam("numberofgames", request.Numberofgames),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNhlApi>>(),
            NhlV3StatsPlayerGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNhlApi"/> of <see cref="NhlV3StatsPlayerGameLogsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Specify a season, a player, and number of games (either an integer or &lt;code&gt;all&lt;/code&gt;) to see all of their box score logs. Refreshed after their most recent game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameNhlApi>, NhlV3StatsPlayerGameLogsBySeasonError>> NhlV3StatsPlayerGameLogsBySeasonAsResult(NhlV3StatsPlayerGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/PlayerGameStatsBySeason/{season}/{playerid}/{numberofgames}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("playerid", request.Playerid),
                new TemplateParam("numberofgames", request.Numberofgames),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNhlApi>>(),
            NhlV3StatsPlayerGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsPlayerGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games on a given date after each game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameNhlApi>> NhlV3StatsPlayerGameStatsByDateFinal(NhlV3StatsPlayerGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/PlayerGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNhlApi>>(),
            NhlV3StatsPlayerGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNhlApi"/> of <see cref="NhlV3StatsPlayerGameStatsByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games on a given date after each game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameNhlApi>, NhlV3StatsPlayerGameStatsByDateFinalError>> NhlV3StatsPlayerGameStatsByDateFinalAsResult(NhlV3StatsPlayerGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/PlayerGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNhlApi>>(),
            NhlV3StatsPlayerGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsPlayerGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given date, updated live as the game takes place.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameNhlApi>> NhlV3StatsPlayerGameStatsByDateLiveFinal(NhlV3StatsPlayerGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/PlayerGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNhlApi>>(),
            NhlV3StatsPlayerGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNhlApi"/> of <see cref="NhlV3StatsPlayerGameStatsByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given date, updated live as the game takes place.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameNhlApi>, NhlV3StatsPlayerGameStatsByDateLiveFinalError>> NhlV3StatsPlayerGameStatsByDateLiveFinalAsResult(NhlV3StatsPlayerGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/PlayerGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNhlApi>>(),
            NhlV3StatsPlayerGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonNhlApi>> NhlV3StatsPlayerSeasonStats(NhlV3StatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonNhlApi>>(),
            NhlV3StatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonNhlApi"/> of <see cref="NhlV3StatsPlayerSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonNhlApi>, NhlV3StatsPlayerSeasonStatsError>> NhlV3StatsPlayerSeasonStatsAsResult(NhlV3StatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonNhlApi>>(),
            NhlV3StatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsPlayerSeasonStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for a given team's players in a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonNhlApi>> NhlV3StatsPlayerSeasonStatsByTeam(NhlV3StatsPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonNhlApi>>(),
            NhlV3StatsPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonNhlApi"/> of <see cref="NhlV3StatsPlayerSeasonStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for a given team's players in a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonNhlApi>, NhlV3StatsPlayerSeasonStatsByTeamError>> NhlV3StatsPlayerSeasonStatsByTeamAsResult(NhlV3StatsPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonNhlApi>>(),
            NhlV3StatsPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsTeamGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a given team's game in a given week after the game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameNhlApi>> NhlV3StatsTeamGameStatsByDateFinal(NhlV3StatsTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameNhlApi>>(),
            NhlV3StatsTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameNhlApi"/> of <see cref="NhlV3StatsTeamGameStatsByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a given team's game in a given week after the game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameNhlApi>, NhlV3StatsTeamGameStatsByDateFinalError>> NhlV3StatsTeamGameStatsByDateFinalAsResult(NhlV3StatsTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameNhlApi>>(),
            NhlV3StatsTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Stats Allowed - by Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3StatsTeamStatsAllowedByPositionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Aggregated season stats allowed by each team against a given position (e.g. C, LW.)
    /// </remarks>
    public Task<IReadOnlyList<TeamSeasonNhlApi>> NhlV3StatsTeamStatsAllowedByPosition(NhlV3StatsTeamStatsAllowedByPositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/stats/{format}/TeamStatsAllowedByPosition/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonNhlApi>>(),
            NhlV3StatsTeamStatsAllowedByPositionError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Stats Allowed - by Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonNhlApi"/> of <see cref="NhlV3StatsTeamStatsAllowedByPositionError"/> instance.</returns>
    /// <remarks>
    /// Aggregated season stats allowed by each team against a given position (e.g. C, LW.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamSeasonNhlApi>, NhlV3StatsTeamStatsAllowedByPositionError>> NhlV3StatsTeamStatsAllowedByPositionAsResult(NhlV3StatsTeamStatsAllowedByPositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/stats/{format}/TeamStatsAllowedByPosition/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonNhlApi>>(),
            NhlV3StatsTeamStatsAllowedByPositionError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
