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
using SportsDataIo.Requests.NbaV3Stats;

namespace SportsDataIo.Api;

public sealed class NbaV3Stats
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NbaV3Stats(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// All-Stars
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerInfoNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsAllStarsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of players selected for the All-Star Game for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerInfoNbaApi>> NbaV3StatsAllStars(NbaV3StatsAllStarsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/AllStars/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerInfoNbaApi>>(),
            NbaV3StatsAllStarsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// All-Stars
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerInfoNbaApi"/> of <see cref="NbaV3StatsAllStarsError"/> instance.</returns>
    /// <remarks>
    /// A list of players selected for the All-Star Game for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerInfoNbaApi>, NbaV3StatsAllStarsError>> NbaV3StatsAllStarsAsResult(NbaV3StatsAllStarsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/AllStars/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerInfoNbaApi>>(),
            NbaV3StatsAllStarsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScore"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsBoxScoreFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<BoxScore> NbaV3StatsBoxScoreFinal(NbaV3StatsBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/BoxScoreFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScore>(),
            NbaV3StatsBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScore"/> of <see cref="NbaV3StatsBoxScoreFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<BoxScore, NbaV3StatsBoxScoreFinalError>> NbaV3StatsBoxScoreFinalAsResult(NbaV3StatsBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/BoxScoreFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScore>(),
            NbaV3StatsBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScore"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsBoxScoreLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<BoxScore> NbaV3StatsBoxScoreLiveFinal(NbaV3StatsBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/BoxScore/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScore>(),
            NbaV3StatsBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScore"/> of <see cref="NbaV3StatsBoxScoreLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<ApiResult<BoxScore, NbaV3StatsBoxScoreLiveFinalError>> NbaV3StatsBoxScoreLiveFinalAsResult(NbaV3StatsBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/BoxScore/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScore>(),
            NbaV3StatsBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsBoxScoresByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<IReadOnlyList<BoxScore>> NbaV3StatsBoxScoresByDateFinal(NbaV3StatsBoxScoresByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/BoxScoresFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore>>(),
            NbaV3StatsBoxScoresByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore"/> of <see cref="NbaV3StatsBoxScoresByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScore>, NbaV3StatsBoxScoresByDateFinalError>> NbaV3StatsBoxScoresByDateFinalAsResult(NbaV3StatsBoxScoresByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/BoxScoresFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore>>(),
            NbaV3StatsBoxScoresByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsBoxScoresByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<BoxScore>> NbaV3StatsBoxScoresByDateLiveFinal(NbaV3StatsBoxScoresByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/BoxScores/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore>>(),
            NbaV3StatsBoxScoresByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore"/> of <see cref="NbaV3StatsBoxScoresByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScore>, NbaV3StatsBoxScoresByDateLiveFinalError>> NbaV3StatsBoxScoresByDateLiveFinalAsResult(NbaV3StatsBoxScoresByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/BoxScores/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore>>(),
            NbaV3StatsBoxScoresByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Delta - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsBoxScoresDeltaByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all box scores for a given date, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<BoxScore>> NbaV3StatsBoxScoresDeltaByDate(NbaV3StatsBoxScoresDeltaByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/BoxScoresDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore>>(),
            NbaV3StatsBoxScoresDeltaByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Delta - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScore"/> of <see cref="NbaV3StatsBoxScoresDeltaByDateError"/> instance.</returns>
    /// <remarks>
    /// This method returns all box scores for a given date, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScore>, NbaV3StatsBoxScoresDeltaByDateError>> NbaV3StatsBoxScoresDeltaByDateAsResult(NbaV3StatsBoxScoresDeltaByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/BoxScoresDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScore>>(),
            NbaV3StatsBoxScoresDeltaByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGameNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsFantasyPointsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A simple list of fantasy points scored for all players who took part in games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<FantasyGameNbaApi>> NbaV3StatsFantasyPointsByDate(NbaV3StatsFantasyPointsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/FantasyGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGameNbaApi>>(),
            NbaV3StatsFantasyPointsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGameNbaApi"/> of <see cref="NbaV3StatsFantasyPointsByDateError"/> instance.</returns>
    /// <remarks>
    /// A simple list of fantasy points scored for all players who took part in games on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FantasyGameNbaApi>, NbaV3StatsFantasyPointsByDateError>> NbaV3StatsFantasyPointsByDateAsResult(NbaV3StatsFantasyPointsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/FantasyGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGameNbaApi>>(),
            NbaV3StatsFantasyPointsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsPlayerGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Specify a season, a player, and number of games (either an integer or &lt;code&gt;all&lt;/code&gt;) to see all of their box score logs. Refreshed after their most recent game is complete.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameNbaApi>> NbaV3StatsPlayerGameLogsBySeason(NbaV3StatsPlayerGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/PlayerGameStatsBySeason/{season}/{playerid}/{numberofgames}"),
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
            JsonResponse.Create<IReadOnlyList<PlayerGameNbaApi>>(),
            NbaV3StatsPlayerGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNbaApi"/> of <see cref="NbaV3StatsPlayerGameLogsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Specify a season, a player, and number of games (either an integer or &lt;code&gt;all&lt;/code&gt;) to see all of their box score logs. Refreshed after their most recent game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameNbaApi>, NbaV3StatsPlayerGameLogsBySeasonError>> NbaV3StatsPlayerGameLogsBySeasonAsResult(NbaV3StatsPlayerGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/PlayerGameStatsBySeason/{season}/{playerid}/{numberofgames}"),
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
            JsonResponse.Create<IReadOnlyList<PlayerGameNbaApi>>(),
            NbaV3StatsPlayerGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsPlayerGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games on a given date after each game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameNbaApi>> NbaV3StatsPlayerGameStatsByDateFinal(NbaV3StatsPlayerGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/PlayerGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNbaApi>>(),
            NbaV3StatsPlayerGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNbaApi"/> of <see cref="NbaV3StatsPlayerGameStatsByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games on a given date after each game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameNbaApi>, NbaV3StatsPlayerGameStatsByDateFinalError>> NbaV3StatsPlayerGameStatsByDateFinalAsResult(NbaV3StatsPlayerGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/PlayerGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNbaApi>>(),
            NbaV3StatsPlayerGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsPlayerGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given date, updated live as the game takes place.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameNbaApi>> NbaV3StatsPlayerGameStatsByDateLiveFinal(NbaV3StatsPlayerGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/PlayerGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNbaApi>>(),
            NbaV3StatsPlayerGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameNbaApi"/> of <see cref="NbaV3StatsPlayerGameStatsByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given date, updated live as the game takes place.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameNbaApi>, NbaV3StatsPlayerGameStatsByDateLiveFinalError>> NbaV3StatsPlayerGameStatsByDateLiveFinalAsResult(NbaV3StatsPlayerGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/PlayerGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameNbaApi>>(),
            NbaV3StatsPlayerGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonNbaApi>> NbaV3StatsPlayerSeasonStats(NbaV3StatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonNbaApi>>(),
            NbaV3StatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonNbaApi"/> of <see cref="NbaV3StatsPlayerSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonNbaApi>, NbaV3StatsPlayerSeasonStatsError>> NbaV3StatsPlayerSeasonStatsAsResult(NbaV3StatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonNbaApi>>(),
            NbaV3StatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsPlayerSeasonStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for a given team's players in a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonNbaApi>> NbaV3StatsPlayerSeasonStatsByTeam(NbaV3StatsPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonNbaApi>>(),
            NbaV3StatsPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonNbaApi"/> of <see cref="NbaV3StatsPlayerSeasonStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for a given team's players in a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonNbaApi>, NbaV3StatsPlayerSeasonStatsByTeamError>> NbaV3StatsPlayerSeasonStatsByTeamAsResult(NbaV3StatsPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonNbaApi>>(),
            NbaV3StatsPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsTeamGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a games on a given date, delivered as each game concludes.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameNbaApi>> NbaV3StatsTeamGameStatsByDateFinal(NbaV3StatsTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameNbaApi>>(),
            NbaV3StatsTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameNbaApi"/> of <see cref="NbaV3StatsTeamGameStatsByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a games on a given date, delivered as each game concludes.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameNbaApi>, NbaV3StatsTeamGameStatsByDateFinalError>> NbaV3StatsTeamGameStatsByDateFinalAsResult(NbaV3StatsTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameNbaApi>>(),
            NbaV3StatsTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Stats Allowed - by Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3StatsTeamStatsAllowedByPositionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// For each team, deliveres a season total of statistical records for their opponents' positions (e.g. all field goals made against this team by Centers.)
    /// </remarks>
    public Task<IReadOnlyList<TeamSeasonNbaApi>> NbaV3StatsTeamStatsAllowedByPosition(NbaV3StatsTeamStatsAllowedByPositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/stats/{format}/TeamStatsAllowedByPosition/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonNbaApi>>(),
            NbaV3StatsTeamStatsAllowedByPositionError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Stats Allowed - by Position
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonNbaApi"/> of <see cref="NbaV3StatsTeamStatsAllowedByPositionError"/> instance.</returns>
    /// <remarks>
    /// For each team, deliveres a season total of statistical records for their opponents' positions (e.g. all field goals made against this team by Centers.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamSeasonNbaApi>, NbaV3StatsTeamStatsAllowedByPositionError>> NbaV3StatsTeamStatsAllowedByPositionAsResult(NbaV3StatsTeamStatsAllowedByPositionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/stats/{format}/TeamStatsAllowedByPosition/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonNbaApi>>(),
            NbaV3StatsTeamStatsAllowedByPositionError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
