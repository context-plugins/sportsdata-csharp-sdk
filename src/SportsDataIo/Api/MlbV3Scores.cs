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
using SportsDataIo.Requests.MlbV3Scores;

namespace SportsDataIo.Api;

public sealed class MlbV3Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MlbV3Scores(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresAreGamesInProgressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns &lt;code&gt;true&lt;/code&gt; if there is at least one game being played at the time of the request or &lt;code&gt;false&lt;/code&gt; if there are none.
    /// </remarks>
    public Task<bool> MlbV3ScoresAreGamesInProgress(MlbV3ScoresAreGamesInProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            MlbV3ScoresAreGamesInProgressError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Are Games In Progress
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="bool"/> of <see cref="MlbV3ScoresAreGamesInProgressError"/> instance.</returns>
    /// <remarks>
    /// Returns &lt;code&gt;true&lt;/code&gt; if there is at least one game being played at the time of the request or &lt;code&gt;false&lt;/code&gt; if there are none.
    /// </remarks>
    public Task<ApiResult<bool, MlbV3ScoresAreGamesInProgressError>> MlbV3ScoresAreGamesInProgressAsResult(MlbV3ScoresAreGamesInProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            MlbV3ScoresAreGamesInProgressError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresGamesByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the innings scores and full-time score, delivered as the game ends.
    /// </remarks>
    public Task<IReadOnlyList<GameMlbApi>> MlbV3ScoresGamesByDateFinal(MlbV3ScoresGamesByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameMlbApi>>(),
            MlbV3ScoresGamesByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameMlbApi"/> of <see cref="MlbV3ScoresGamesByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the innings scores and full-time score, delivered as the game ends.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameMlbApi>, MlbV3ScoresGamesByDateFinalError>> MlbV3ScoresGamesByDateFinalAsResult(MlbV3ScoresGamesByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameMlbApi>>(),
            MlbV3ScoresGamesByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresGamesByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes innings, scores, pitch count etc. Gameday info includes referee, weather, TV channel etc.
    /// </remarks>
    public Task<IReadOnlyList<GameMlbApi>> MlbV3ScoresGamesByDateLiveFinal(MlbV3ScoresGamesByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameMlbApi>>(),
            MlbV3ScoresGamesByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameMlbApi"/> of <see cref="MlbV3ScoresGamesByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes innings, scores, pitch count etc. Gameday info includes referee, weather, TV channel etc.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameMlbApi>, MlbV3ScoresGamesByDateLiveFinalError>> MlbV3ScoresGamesByDateLiveFinalAsResult(MlbV3ScoresGamesByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameMlbApi>>(),
            MlbV3ScoresGamesByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresGamesBasicByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the innings scores and final score, for simple applications. Delivered after the game ends.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasicMlbApi>> MlbV3ScoresGamesBasicByDateFinal(MlbV3ScoresGamesBasicByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/ScoresBasicFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicMlbApi>>(),
            MlbV3ScoresGamesBasicByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicMlbApi"/> of <see cref="MlbV3ScoresGamesBasicByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the innings scores and final score, for simple applications. Delivered after the game ends.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScoreBasicMlbApi>, MlbV3ScoresGamesBasicByDateFinalError>> MlbV3ScoresGamesBasicByDateFinalAsResult(MlbV3ScoresGamesBasicByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/ScoresBasicFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicMlbApi>>(),
            MlbV3ScoresGamesBasicByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresGamesBasicByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint simply delivers the innings count and total score live; no down and distance and no gameday info such as weather.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasicMlbApi>> MlbV3ScoresGamesBasicByDateLiveFinal(MlbV3ScoresGamesBasicByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicMlbApi>>(),
            MlbV3ScoresGamesBasicByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicMlbApi"/> of <see cref="MlbV3ScoresGamesBasicByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// This endpoint simply delivers the innings count and total score live; no down and distance and no gameday info such as weather.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScoreBasicMlbApi>, MlbV3ScoresGamesBasicByDateLiveFinalError>> MlbV3ScoresGamesBasicByDateLiveFinalAsResult(MlbV3ScoresGamesBasicByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicMlbApi>>(),
            MlbV3ScoresGamesBasicByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<NewsMlbApi>> MlbV3ScoresNews(MlbV3ScoresNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/News"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsMlbApi>>(),
            MlbV3ScoresNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsMlbApi"/> of <see cref="MlbV3ScoresNewsError"/> instance.</returns>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsMlbApi>, MlbV3ScoresNewsError>> MlbV3ScoresNewsAsResult(MlbV3ScoresNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/News"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsMlbApi>>(),
            MlbV3ScoresNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<NewsMlbApi>> MlbV3ScoresNewsByDate(MlbV3ScoresNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsMlbApi>>(),
            MlbV3ScoresNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsMlbApi"/> of <see cref="MlbV3ScoresNewsByDateError"/> instance.</returns>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsMlbApi>, MlbV3ScoresNewsByDateError>> MlbV3ScoresNewsByDateAsResult(MlbV3ScoresNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsMlbApi>>(),
            MlbV3ScoresNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresPlayerDetailsByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerMlbApi>> MlbV3ScoresPlayerDetailsByActive(MlbV3ScoresPlayerDetailsByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerMlbApi>>(),
            MlbV3ScoresPlayerDetailsByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerMlbApi"/> of <see cref="MlbV3ScoresPlayerDetailsByActiveError"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerMlbApi>, MlbV3ScoresPlayerDetailsByActiveError>> MlbV3ScoresPlayerDetailsByActiveAsResult(MlbV3ScoresPlayerDetailsByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerMlbApi>>(),
            MlbV3ScoresPlayerDetailsByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresPlayerDetailsByFreeAgentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available free agents unattached to a team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerMlbApi>> MlbV3ScoresPlayerDetailsByFreeAgents(MlbV3ScoresPlayerDetailsByFreeAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/FreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerMlbApi>>(),
            MlbV3ScoresPlayerDetailsByFreeAgentsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerMlbApi"/> of <see cref="MlbV3ScoresPlayerDetailsByFreeAgentsError"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available free agents unattached to a team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerMlbApi>, MlbV3ScoresPlayerDetailsByFreeAgentsError>> MlbV3ScoresPlayerDetailsByFreeAgentsAsResult(MlbV3ScoresPlayerDetailsByFreeAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/FreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerMlbApi>>(),
            MlbV3ScoresPlayerDetailsByFreeAgentsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresPlayerProfilesByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A more stripped-down list of players on a given team, for simple applications, including all active players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasicMlbApi>> MlbV3ScoresPlayerProfilesByActive(MlbV3ScoresPlayerProfilesByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/PlayersByActive"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicMlbApi>>(),
            MlbV3ScoresPlayerProfilesByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicMlbApi"/> of <see cref="MlbV3ScoresPlayerProfilesByActiveError"/> instance.</returns>
    /// <remarks>
    /// A more stripped-down list of players on a given team, for simple applications, including all active players.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerBasicMlbApi>, MlbV3ScoresPlayerProfilesByActiveError>> MlbV3ScoresPlayerProfilesByActiveAsResult(MlbV3ScoresPlayerProfilesByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/PlayersByActive"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicMlbApi>>(),
            MlbV3ScoresPlayerProfilesByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresPlayerProfilesByFreeAgentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A more stripped-down list of players on a given team, for simple applications, sorted by free agents.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasicMlbApi>> MlbV3ScoresPlayerProfilesByFreeAgents(MlbV3ScoresPlayerProfilesByFreeAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/PlayersByFreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicMlbApi>>(),
            MlbV3ScoresPlayerProfilesByFreeAgentsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicMlbApi"/> of <see cref="MlbV3ScoresPlayerProfilesByFreeAgentsError"/> instance.</returns>
    /// <remarks>
    /// A more stripped-down list of players on a given team, for simple applications, sorted by free agents.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerBasicMlbApi>, MlbV3ScoresPlayerProfilesByFreeAgentsError>> MlbV3ScoresPlayerProfilesByFreeAgentsAsResult(MlbV3ScoresPlayerProfilesByFreeAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/PlayersByFreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicMlbApi>>(),
            MlbV3ScoresPlayerProfilesByFreeAgentsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresPlayerProfilesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A more stripped-down list of players on a given team, for simple applications.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasicMlbApi>> MlbV3ScoresPlayerProfilesByTeam(MlbV3ScoresPlayerProfilesByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/PlayersBasic/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicMlbApi>>(),
            MlbV3ScoresPlayerProfilesByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasicMlbApi"/> of <see cref="MlbV3ScoresPlayerProfilesByTeamError"/> instance.</returns>
    /// <remarks>
    /// A more stripped-down list of players on a given team, for simple applications.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerBasicMlbApi>, MlbV3ScoresPlayerProfilesByTeamError>> MlbV3ScoresPlayerProfilesByTeamAsResult(MlbV3ScoresPlayerProfilesByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/PlayersBasic/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasicMlbApi>>(),
            MlbV3ScoresPlayerProfilesByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Players Details - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresPlayersDetailsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available players by team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerMlbApi>> MlbV3ScoresPlayersDetailsByTeam(MlbV3ScoresPlayersDetailsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/Players/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerMlbApi>>(),
            MlbV3ScoresPlayersDetailsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Players Details - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerMlbApi"/> of <see cref="MlbV3ScoresPlayersDetailsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available players by team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerMlbApi>, MlbV3ScoresPlayersDetailsByTeamError>> MlbV3ScoresPlayersDetailsByTeamAsResult(MlbV3ScoresPlayersDetailsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/Players/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerMlbApi>>(),
            MlbV3ScoresPlayersDetailsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), weather conditions, and broadcast information.
    /// </remarks>
    public Task<IReadOnlyList<GameMlbApi>> MlbV3ScoresSchedules(MlbV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/Games/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameMlbApi>>(),
            MlbV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameMlbApi"/> of <see cref="MlbV3ScoresSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), weather conditions, and broadcast information.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameMlbApi>, MlbV3ScoresSchedulesError>> MlbV3ScoresSchedulesAsResult(MlbV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/Games/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameMlbApi>>(),
            MlbV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasicMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresSchedulesBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<IReadOnlyList<ScheduleBasicMlbApi>> MlbV3ScoresSchedulesBasic(MlbV3ScoresSchedulesBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/SchedulesBasic/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasicMlbApi>>(),
            MlbV3ScoresSchedulesBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasicMlbApi"/> of <see cref="MlbV3ScoresSchedulesBasicError"/> instance.</returns>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScheduleBasicMlbApi>, MlbV3ScoresSchedulesBasicError>> MlbV3ScoresSchedulesBasicAsResult(MlbV3ScoresSchedulesBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/SchedulesBasic/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasicMlbApi>>(),
            MlbV3ScoresSchedulesBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SeasonMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<SeasonMlbApi> MlbV3ScoresSeasonCurrent(MlbV3ScoresSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SeasonMlbApi>(),
            MlbV3ScoresSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SeasonMlbApi"/> of <see cref="MlbV3ScoresSeasonCurrentError"/> instance.</returns>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<ApiResult<SeasonMlbApi, MlbV3ScoresSeasonCurrentError>> MlbV3ScoresSeasonCurrentAsResult(MlbV3ScoresSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SeasonMlbApi>(),
            MlbV3ScoresSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StadiumMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresStadiumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all stadiums in the league with capacity, surface, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<IReadOnlyList<StadiumMlbApi>> MlbV3ScoresStadiums(MlbV3ScoresStadiumsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/Stadiums"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StadiumMlbApi>>(),
            MlbV3ScoresStadiumsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StadiumMlbApi"/> of <see cref="MlbV3ScoresStadiumsError"/> instance.</returns>
    /// <remarks>
    /// Returns all stadiums in the league with capacity, surface, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<StadiumMlbApi>, MlbV3ScoresStadiumsError>> MlbV3ScoresStadiumsAsResult(MlbV3ScoresStadiumsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/Stadiums"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StadiumMlbApi>>(),
            MlbV3ScoresStadiumsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StandingMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresStandingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Includes regular season standings in division and league, from which postseason seeding can be derived.
    /// </remarks>
    public Task<IReadOnlyList<StandingMlbApi>> MlbV3ScoresStandings(MlbV3ScoresStandingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/Standings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StandingMlbApi>>(),
            MlbV3ScoresStandingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StandingMlbApi"/> of <see cref="MlbV3ScoresStandingsError"/> instance.</returns>
    /// <remarks>
    /// Includes regular season standings in division and league, from which postseason seeding can be derived.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<StandingMlbApi>, MlbV3ScoresStandingsError>> MlbV3ScoresStandingsAsResult(MlbV3ScoresStandingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/Standings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StandingMlbApi>>(),
            MlbV3ScoresStandingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresTeamGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Game by game log of total team statistics.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameMlbApi>> MlbV3ScoresTeamGameLogsBySeason(MlbV3ScoresTeamGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/TeamGameStatsBySeason/{season}/{teamid}/{numberofgames}"),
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
            JsonResponse.Create<IReadOnlyList<TeamGameMlbApi>>(),
            MlbV3ScoresTeamGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameMlbApi"/> of <see cref="MlbV3ScoresTeamGameLogsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Game by game log of total team statistics.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameMlbApi>, MlbV3ScoresTeamGameLogsBySeasonError>> MlbV3ScoresTeamGameLogsBySeasonAsResult(MlbV3ScoresTeamGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/TeamGameStatsBySeason/{season}/{teamid}/{numberofgames}"),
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
            JsonResponse.Create<IReadOnlyList<TeamGameMlbApi>>(),
            MlbV3ScoresTeamGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresTeamGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for all games on a given date after the game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameMlbApi>> MlbV3ScoresTeamGameStatsByDateFinal(MlbV3ScoresTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameMlbApi>>(),
            MlbV3ScoresTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameMlbApi"/> of <see cref="MlbV3ScoresTeamGameStatsByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for all games on a given date after the game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameMlbApi>, MlbV3ScoresTeamGameStatsByDateFinalError>> MlbV3ScoresTeamGameStatsByDateFinalAsResult(MlbV3ScoresTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameMlbApi>>(),
            MlbV3ScoresTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresTeamGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a given team's game in a given week, both live and post-game.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameMlbApi>> MlbV3ScoresTeamGameStatsByDateLiveFinal(MlbV3ScoresTeamGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/TeamGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameMlbApi>>(),
            MlbV3ScoresTeamGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameMlbApi"/> of <see cref="MlbV3ScoresTeamGameStatsByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a given team's game in a given week, both live and post-game.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameMlbApi>, MlbV3ScoresTeamGameStatsByDateLiveFinalError>> MlbV3ScoresTeamGameStatsByDateLiveFinalAsResult(MlbV3ScoresTeamGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/TeamGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameMlbApi>>(),
            MlbV3ScoresTeamGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresTeamProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, league and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<TeamMlbApi>> MlbV3ScoresTeamProfilesAll(MlbV3ScoresTeamProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/AllTeams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamMlbApi>>(),
            MlbV3ScoresTeamProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamMlbApi"/> of <see cref="MlbV3ScoresTeamProfilesAllError"/> instance.</returns>
    /// <remarks>
    /// Full team information: team name and city, league and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamMlbApi>, MlbV3ScoresTeamProfilesAllError>> MlbV3ScoresTeamProfilesAllAsResult(MlbV3ScoresTeamProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/AllTeams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamMlbApi>>(),
            MlbV3ScoresTeamProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresTeamProfilesByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, league and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the teams currently active in the league.
    /// </remarks>
    public Task<IReadOnlyList<TeamMlbApi>> MlbV3ScoresTeamProfilesByActive(MlbV3ScoresTeamProfilesByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/teams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamMlbApi>>(),
            MlbV3ScoresTeamProfilesByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamMlbApi"/> of <see cref="MlbV3ScoresTeamProfilesByActiveError"/> instance.</returns>
    /// <remarks>
    /// Full team information: team name and city, league and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the teams currently active in the league.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamMlbApi>, MlbV3ScoresTeamProfilesByActiveError>> MlbV3ScoresTeamProfilesByActiveAsResult(MlbV3ScoresTeamProfilesByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/teams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamMlbApi>>(),
            MlbV3ScoresTeamProfilesByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresTeamProfilesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of teams playing in a specified season, with their profile info.
    /// </remarks>
    public Task<IReadOnlyList<TeamMlbApi>> MlbV3ScoresTeamProfilesBySeason(MlbV3ScoresTeamProfilesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/teams/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamMlbApi>>(),
            MlbV3ScoresTeamProfilesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamMlbApi"/> of <see cref="MlbV3ScoresTeamProfilesBySeasonError"/> instance.</returns>
    /// <remarks>
    /// List of teams playing in a specified season, with their profile info.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamMlbApi>, MlbV3ScoresTeamProfilesBySeasonError>> MlbV3ScoresTeamProfilesBySeasonAsResult(MlbV3ScoresTeamProfilesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/teams/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamMlbApi>>(),
            MlbV3ScoresTeamProfilesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresTeamSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<IReadOnlyList<TeamSeasonMlbApi>> MlbV3ScoresTeamSeasonStats(MlbV3ScoresTeamSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonMlbApi>>(),
            MlbV3ScoresTeamSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonMlbApi"/> of <see cref="MlbV3ScoresTeamSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamSeasonMlbApi>, MlbV3ScoresTeamSeasonStatsError>> MlbV3ScoresTeamSeasonStatsAsResult(MlbV3ScoresTeamSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonMlbApi>>(),
            MlbV3ScoresTeamSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TransactionMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ScoresTransactionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of transactions, such as assignments, placement on the injury list, player trades etc., delivered by date.
    /// </remarks>
    public Task<IReadOnlyList<TransactionMlbApi>> MlbV3ScoresTransactions(MlbV3ScoresTransactionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/scores/{format}/TransactionsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TransactionMlbApi>>(),
            MlbV3ScoresTransactionsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Transactions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TransactionMlbApi"/> of <see cref="MlbV3ScoresTransactionsError"/> instance.</returns>
    /// <remarks>
    /// A list of transactions, such as assignments, placement on the injury list, player trades etc., delivered by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TransactionMlbApi>, MlbV3ScoresTransactionsError>> MlbV3ScoresTransactionsAsResult(MlbV3ScoresTransactionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/scores/{format}/TransactionsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TransactionMlbApi>>(),
            MlbV3ScoresTransactionsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
