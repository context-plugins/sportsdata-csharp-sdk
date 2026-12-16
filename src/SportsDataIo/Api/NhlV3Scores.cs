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
using SportsDataIo.Requests.NhlV3Scores;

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
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresAreGamesInProgressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns &lt;code&gt;true&lt;/code&gt; if there is at least one game being played at the time of the request or &lt;code&gt;false&lt;/code&gt; if there are none.
    /// </remarks>
    public Task<bool> NhlV3ScoresAreGamesInProgress(NhlV3ScoresAreGamesInProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            NhlV3ScoresAreGamesInProgressError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Are Games In Progress
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="bool"/> of <see cref="NhlV3ScoresAreGamesInProgressError"/> instance.</returns>
    /// <remarks>
    /// Returns &lt;code&gt;true&lt;/code&gt; if there is at least one game being played at the time of the request or &lt;code&gt;false&lt;/code&gt; if there are none.
    /// </remarks>
    public Task<ApiResult<bool, NhlV3ScoresAreGamesInProgressError>> NhlV3ScoresAreGamesInProgressAsResult(NhlV3ScoresAreGamesInProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            NhlV3ScoresAreGamesInProgressError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Depth Charts - Goalies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGoalieDepthChart"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresDepthChartsGoaliesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full list of NHL Goalies by Team organized into Depth Charts.
    /// </remarks>
    public Task<IReadOnlyList<TeamGoalieDepthChart>> NhlV3ScoresDepthChartsGoalies(NhlV3ScoresDepthChartsGoaliesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/GoalieDepthCharts"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGoalieDepthChart>>(),
            NhlV3ScoresDepthChartsGoaliesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Depth Charts - Goalies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGoalieDepthChart"/> of <see cref="NhlV3ScoresDepthChartsGoaliesError"/> instance.</returns>
    /// <remarks>
    /// Returns the full list of NHL Goalies by Team organized into Depth Charts.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGoalieDepthChart>, NhlV3ScoresDepthChartsGoaliesError>> NhlV3ScoresDepthChartsGoaliesAsResult(NhlV3ScoresDepthChartsGoaliesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/GoalieDepthCharts"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGoalieDepthChart>>(),
            NhlV3ScoresDepthChartsGoaliesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresGamesByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the period scores and full-time score, delivered as the game ends.
    /// </remarks>
    public Task<IReadOnlyList<GameNhlApi>> NhlV3ScoresGamesByDateFinal(NhlV3ScoresGamesByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameNhlApi>>(),
            NhlV3ScoresGamesByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameNhlApi"/> of <see cref="NhlV3ScoresGamesByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the period scores and full-time score, delivered as the game ends.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameNhlApi>, NhlV3ScoresGamesByDateFinalError>> NhlV3ScoresGamesByDateFinalAsResult(NhlV3ScoresGamesByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameNhlApi>>(),
            NhlV3ScoresGamesByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresGamesByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes half and score info. Gameday info includes TV channel etc
    /// </remarks>
    public Task<IReadOnlyList<GameNhlApi>> NhlV3ScoresGamesByDateLiveFinal(NhlV3ScoresGamesByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameNhlApi>>(),
            NhlV3ScoresGamesByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameNhlApi"/> of <see cref="NhlV3ScoresGamesByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes half and score info. Gameday info includes TV channel etc
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameNhlApi>, NhlV3ScoresGamesByDateLiveFinalError>> NhlV3ScoresGamesByDateLiveFinalAsResult(NhlV3ScoresGamesByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameNhlApi>>(),
            NhlV3ScoresGamesByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresGamesBasicByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the period scores and final score, for simple applications.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasicNhlApi>> NhlV3ScoresGamesBasicByDateFinal(NhlV3ScoresGamesBasicByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/ScoresBasicFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicNhlApi>>(),
            NhlV3ScoresGamesBasicByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicNhlApi"/> of <see cref="NhlV3ScoresGamesBasicByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the period scores and final score, for simple applications.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScoreBasicNhlApi>, NhlV3ScoresGamesBasicByDateFinalError>> NhlV3ScoresGamesBasicByDateFinalAsResult(NhlV3ScoresGamesBasicByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/ScoresBasicFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicNhlApi>>(),
            NhlV3ScoresGamesBasicByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresGamesBasicByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint simply delivers period, clock, period score and total score live; no gameday info is included.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasicNhlApi>> NhlV3ScoresGamesBasicByDateLiveFinal(NhlV3ScoresGamesBasicByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicNhlApi>>(),
            NhlV3ScoresGamesBasicByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicNhlApi"/> of <see cref="NhlV3ScoresGamesBasicByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// This endpoint simply delivers period, clock, period score and total score live; no gameday info is included.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScoreBasicNhlApi>, NhlV3ScoresGamesBasicByDateLiveFinalError>> NhlV3ScoresGamesBasicByDateLiveFinalAsResult(NhlV3ScoresGamesBasicByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicNhlApi>>(),
            NhlV3ScoresGamesBasicByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available.
    /// </remarks>
    public Task<IReadOnlyList<NewsNhlApi>> NhlV3ScoresNews(NhlV3ScoresNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/News"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsNhlApi>>(),
            NhlV3ScoresNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsNhlApi"/> of <see cref="NhlV3ScoresNewsError"/> instance.</returns>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsNhlApi>, NhlV3ScoresNewsError>> NhlV3ScoresNewsAsResult(NhlV3ScoresNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/News"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsNhlApi>>(),
            NhlV3ScoresNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available, called by date.
    /// </remarks>
    public Task<IReadOnlyList<NewsNhlApi>> NhlV3ScoresNewsByDate(NhlV3ScoresNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsNhlApi>>(),
            NhlV3ScoresNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsNhlApi"/> of <see cref="NhlV3ScoresNewsByDateError"/> instance.</returns>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available, called by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsNhlApi>, NhlV3ScoresNewsByDateError>> NhlV3ScoresNewsByDateAsResult(NhlV3ScoresNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsNhlApi>>(),
            NhlV3ScoresNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresPlayerDetailsByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerNhlApi>> NhlV3ScoresPlayerDetailsByActive(NhlV3ScoresPlayerDetailsByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNhlApi>>(),
            NhlV3ScoresPlayerDetailsByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNhlApi"/> of <see cref="NhlV3ScoresPlayerDetailsByActiveError"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerNhlApi>, NhlV3ScoresPlayerDetailsByActiveError>> NhlV3ScoresPlayerDetailsByActiveAsResult(NhlV3ScoresPlayerDetailsByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNhlApi>>(),
            NhlV3ScoresPlayerDetailsByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresPlayerDetailsByActive2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasicNhlApi>> NhlV3ScoresPlayerDetailsByActive2(NhlV3ScoresPlayerDetailsByActive2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/PlayersByActive"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicNhlApi>>(),
            NhlV3ScoresPlayerDetailsByActive2Error.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicNhlApi"/> of <see cref="NhlV3ScoresPlayerDetailsByActive2Error"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerBasicNhlApi>, NhlV3ScoresPlayerDetailsByActive2Error>> NhlV3ScoresPlayerDetailsByActive2AsResult(NhlV3ScoresPlayerDetailsByActive2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/PlayersByActive"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicNhlApi>>(),
            NhlV3ScoresPlayerDetailsByActive2Error.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresPlayerDetailsByFreeAgentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available free agents unattached to a team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerNhlApi>> NhlV3ScoresPlayerDetailsByFreeAgents(NhlV3ScoresPlayerDetailsByFreeAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/FreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNhlApi>>(),
            NhlV3ScoresPlayerDetailsByFreeAgentsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNhlApi"/> of <see cref="NhlV3ScoresPlayerDetailsByFreeAgentsError"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available free agents unattached to a team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerNhlApi>, NhlV3ScoresPlayerDetailsByFreeAgentsError>> NhlV3ScoresPlayerDetailsByFreeAgentsAsResult(NhlV3ScoresPlayerDetailsByFreeAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/FreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNhlApi>>(),
            NhlV3ScoresPlayerDetailsByFreeAgentsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresPlayerDetailsByFreeAgents2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available free agents unattached to a team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasicNhlApi>> NhlV3ScoresPlayerDetailsByFreeAgents2(NhlV3ScoresPlayerDetailsByFreeAgents2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/PlayersByFreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicNhlApi>>(),
            NhlV3ScoresPlayerDetailsByFreeAgents2Error.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicNhlApi"/> of <see cref="NhlV3ScoresPlayerDetailsByFreeAgents2Error"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available free agents unattached to a team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerBasicNhlApi>, NhlV3ScoresPlayerDetailsByFreeAgents2Error>> NhlV3ScoresPlayerDetailsByFreeAgents2AsResult(NhlV3ScoresPlayerDetailsByFreeAgents2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/PlayersByFreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicNhlApi>>(),
            NhlV3ScoresPlayerDetailsByFreeAgents2Error.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Players Details - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresPlayersDetailsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all players on a given team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerNhlApi>> NhlV3ScoresPlayersDetailsByTeam(NhlV3ScoresPlayersDetailsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/Players/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNhlApi>>(),
            NhlV3ScoresPlayersDetailsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Players Details - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNhlApi"/> of <see cref="NhlV3ScoresPlayersDetailsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all players on a given team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerNhlApi>, NhlV3ScoresPlayersDetailsByTeamError>> NhlV3ScoresPlayersDetailsByTeamAsResult(NhlV3ScoresPlayersDetailsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/Players/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNhlApi>>(),
            NhlV3ScoresPlayersDetailsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Players Profiles - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresPlayersProfilesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Roster information for a given team. Player profiles include basic biographical information, position, college, and current team (if attached to a team.) Specify a team tricode parameter to receive all players currently on that team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasicNhlApi>> NhlV3ScoresPlayersProfilesByTeam(NhlV3ScoresPlayersProfilesByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/PlayersBasic/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicNhlApi>>(),
            NhlV3ScoresPlayersProfilesByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Players Profiles - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicNhlApi"/> of <see cref="NhlV3ScoresPlayersProfilesByTeamError"/> instance.</returns>
    /// <remarks>
    /// Roster information for a given team. Player profiles include basic biographical information, position, college, and current team (if attached to a team.) Specify a team tricode parameter to receive all players currently on that team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerBasicNhlApi>, NhlV3ScoresPlayersProfilesByTeamError>> NhlV3ScoresPlayersProfilesByTeamAsResult(NhlV3ScoresPlayersProfilesByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/PlayersBasic/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicNhlApi>>(),
            NhlV3ScoresPlayersProfilesByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Referees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="RefereeNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresRefereesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full list of NHL Referees.
    /// </remarks>
    public Task<IReadOnlyList<RefereeNhlApi>> NhlV3ScoresReferees(NhlV3ScoresRefereesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/Referees"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<RefereeNhlApi>>(),
            NhlV3ScoresRefereesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Referees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="RefereeNhlApi"/> of <see cref="NhlV3ScoresRefereesError"/> instance.</returns>
    /// <remarks>
    /// Returns the full list of NHL Referees.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<RefereeNhlApi>, NhlV3ScoresRefereesError>> NhlV3ScoresRefereesAsResult(NhlV3ScoresRefereesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/Referees"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<RefereeNhlApi>>(),
            NhlV3ScoresRefereesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), weather conditions, and broadcast information.
    /// </remarks>
    public Task<IReadOnlyList<GameNhlApi>> NhlV3ScoresSchedules(NhlV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/Games/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameNhlApi>>(),
            NhlV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameNhlApi"/> of <see cref="NhlV3ScoresSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), weather conditions, and broadcast information.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameNhlApi>, NhlV3ScoresSchedulesError>> NhlV3ScoresSchedulesAsResult(NhlV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/Games/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameNhlApi>>(),
            NhlV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasicNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresSchedulesBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<IReadOnlyList<ScheduleBasicNhlApi>> NhlV3ScoresSchedulesBasic(NhlV3ScoresSchedulesBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/SchedulesBasic/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasicNhlApi>>(),
            NhlV3ScoresSchedulesBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasicNhlApi"/> of <see cref="NhlV3ScoresSchedulesBasicError"/> instance.</returns>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScheduleBasicNhlApi>, NhlV3ScoresSchedulesBasicError>> NhlV3ScoresSchedulesBasicAsResult(NhlV3ScoresSchedulesBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/SchedulesBasic/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasicNhlApi>>(),
            NhlV3ScoresSchedulesBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SeasonNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<SeasonNhlApi> NhlV3ScoresSeasonCurrent(NhlV3ScoresSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SeasonNhlApi>(),
            NhlV3ScoresSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SeasonNhlApi"/> of <see cref="NhlV3ScoresSeasonCurrentError"/> instance.</returns>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<ApiResult<SeasonNhlApi, NhlV3ScoresSeasonCurrentError>> NhlV3ScoresSeasonCurrentAsResult(NhlV3ScoresSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SeasonNhlApi>(),
            NhlV3ScoresSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StadiumNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresStadiumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all stadiums in the league with capacity, surface, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<IReadOnlyList<StadiumNhlApi>> NhlV3ScoresStadiums(NhlV3ScoresStadiumsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/Stadiums"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StadiumNhlApi>>(),
            NhlV3ScoresStadiumsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StadiumNhlApi"/> of <see cref="NhlV3ScoresStadiumsError"/> instance.</returns>
    /// <remarks>
    /// Returns all stadiums in the league with capacity, surface, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<StadiumNhlApi>, NhlV3ScoresStadiumsError>> NhlV3ScoresStadiumsAsResult(NhlV3ScoresStadiumsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/Stadiums"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StadiumNhlApi>>(),
            NhlV3ScoresStadiumsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StandingNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresStandingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Includes regular season standings in division and conference, from which postseason seeding can be derived.
    /// </remarks>
    public Task<IReadOnlyList<StandingNhlApi>> NhlV3ScoresStandings(NhlV3ScoresStandingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/Standings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StandingNhlApi>>(),
            NhlV3ScoresStandingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StandingNhlApi"/> of <see cref="NhlV3ScoresStandingsError"/> instance.</returns>
    /// <remarks>
    /// Includes regular season standings in division and conference, from which postseason seeding can be derived.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<StandingNhlApi>, NhlV3ScoresStandingsError>> NhlV3ScoresStandingsAsResult(NhlV3ScoresStandingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/Standings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StandingNhlApi>>(),
            NhlV3ScoresStandingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresTeamGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Game-by-game log of total team statistics for a given season, split up by game (not aggregated into season totals.)
    /// </remarks>
    public Task<IReadOnlyList<TeamGameNhlApi>> NhlV3ScoresTeamGameLogsBySeason(NhlV3ScoresTeamGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/TeamGameStatsBySeason/{season}/{teamid}/{numberofgames}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("teamid", request.Teamid),
                new TemplateParam("numberofgames", request.Numberofgames),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameNhlApi>>(),
            NhlV3ScoresTeamGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameNhlApi"/> of <see cref="NhlV3ScoresTeamGameLogsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Game-by-game log of total team statistics for a given season, split up by game (not aggregated into season totals.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameNhlApi>, NhlV3ScoresTeamGameLogsBySeasonError>> NhlV3ScoresTeamGameLogsBySeasonAsResult(NhlV3ScoresTeamGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/TeamGameStatsBySeason/{season}/{teamid}/{numberofgames}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("teamid", request.Teamid),
                new TemplateParam("numberofgames", request.Numberofgames),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameNhlApi>>(),
            NhlV3ScoresTeamGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresTeamGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for all games on a given date, both live and post-game.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameNhlApi>> NhlV3ScoresTeamGameStatsByDateLiveFinal(NhlV3ScoresTeamGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/TeamGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameNhlApi>>(),
            NhlV3ScoresTeamGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameNhlApi"/> of <see cref="NhlV3ScoresTeamGameStatsByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for all games on a given date, both live and post-game.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameNhlApi>, NhlV3ScoresTeamGameStatsByDateLiveFinalError>> NhlV3ScoresTeamGameStatsByDateLiveFinalAsResult(NhlV3ScoresTeamGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/TeamGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameNhlApi>>(),
            NhlV3ScoresTeamGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresTeamProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<TeamNhlApi>> NhlV3ScoresTeamProfilesAll(NhlV3ScoresTeamProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/AllTeams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamNhlApi>>(),
            NhlV3ScoresTeamProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamNhlApi"/> of <see cref="NhlV3ScoresTeamProfilesAllError"/> instance.</returns>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamNhlApi>, NhlV3ScoresTeamProfilesAllError>> NhlV3ScoresTeamProfilesAllAsResult(NhlV3ScoresTeamProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/AllTeams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamNhlApi>>(),
            NhlV3ScoresTeamProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresTeamProfilesByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the teams currently active in the league.
    /// </remarks>
    public Task<IReadOnlyList<TeamNhlApi>> NhlV3ScoresTeamProfilesByActive(NhlV3ScoresTeamProfilesByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/teams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamNhlApi>>(),
            NhlV3ScoresTeamProfilesByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamNhlApi"/> of <see cref="NhlV3ScoresTeamProfilesByActiveError"/> instance.</returns>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the teams currently active in the league.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamNhlApi>, NhlV3ScoresTeamProfilesByActiveError>> NhlV3ScoresTeamProfilesByActiveAsResult(NhlV3ScoresTeamProfilesByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/teams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamNhlApi>>(),
            NhlV3ScoresTeamProfilesByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresTeamProfilesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the active teams for a given season.
    /// </remarks>
    public Task<IReadOnlyList<TeamNhlApi>> NhlV3ScoresTeamProfilesBySeason(NhlV3ScoresTeamProfilesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/teams/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamNhlApi>>(),
            NhlV3ScoresTeamProfilesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamNhlApi"/> of <see cref="NhlV3ScoresTeamProfilesBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the active teams for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamNhlApi>, NhlV3ScoresTeamProfilesBySeasonError>> NhlV3ScoresTeamProfilesBySeasonAsResult(NhlV3ScoresTeamProfilesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/teams/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamNhlApi>>(),
            NhlV3ScoresTeamProfilesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresTeamSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<IReadOnlyList<TeamSeasonNhlApi>> NhlV3ScoresTeamSeasonStats(NhlV3ScoresTeamSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonNhlApi>>(),
            NhlV3ScoresTeamSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonNhlApi"/> of <see cref="NhlV3ScoresTeamSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamSeasonNhlApi>, NhlV3ScoresTeamSeasonStatsError>> NhlV3ScoresTeamSeasonStatsAsResult(NhlV3ScoresTeamSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonNhlApi>>(),
            NhlV3ScoresTeamSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TransactionNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ScoresTransactionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Transactions, such as injuries and assignments and trades, are organized here by date.
    /// </remarks>
    public Task<IReadOnlyList<TransactionNhlApi>> NhlV3ScoresTransactions(NhlV3ScoresTransactionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/scores/{format}/TransactionsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TransactionNhlApi>>(),
            NhlV3ScoresTransactionsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TransactionNhlApi"/> of <see cref="NhlV3ScoresTransactionsError"/> instance.</returns>
    /// <remarks>
    /// Transactions, such as injuries and assignments and trades, are organized here by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TransactionNhlApi>, NhlV3ScoresTransactionsError>> NhlV3ScoresTransactionsAsResult(NhlV3ScoresTransactionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/scores/{format}/TransactionsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TransactionNhlApi>>(),
            NhlV3ScoresTransactionsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
