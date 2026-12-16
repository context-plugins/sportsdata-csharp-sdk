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
using SportsDataIo.Requests.NflV3PlayByPlay;

namespace SportsDataIo.Api;

public sealed class NflV3PlayByPlay
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NflV3PlayByPlay(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Play By Play - by Team [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3PbpPlayByPlayByTeamFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by team.
    /// </remarks>
    public Task<PlayByPlay> NflV3PbpPlayByPlayByTeamFinal(NflV3PbpPlayByPlayByTeamFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlayFinal/{season}/{week}/{hometeam}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("hometeam", request.Hometeam),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayByTeamFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play - by Team [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayByPlay"/> of <see cref="NflV3PbpPlayByPlayByTeamFinalError"/> instance.</returns>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by team.
    /// </remarks>
    public Task<ApiResult<PlayByPlay, NflV3PbpPlayByPlayByTeamFinalError>> NflV3PbpPlayByPlayByTeamFinalAsResult(NflV3PbpPlayByPlayByTeamFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlayFinal/{season}/{week}/{hometeam}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("hometeam", request.Hometeam),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayByTeamFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play - by Team [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3PbpPlayByPlayByTeamLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by team.
    /// </remarks>
    public Task<PlayByPlay> NflV3PbpPlayByPlayByTeamLiveFinal(NflV3PbpPlayByPlayByTeamLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlay/{season}/{week}/{hometeam}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("hometeam", request.Hometeam),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayByTeamLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play - by Team [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayByPlay"/> of <see cref="NflV3PbpPlayByPlayByTeamLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by team.
    /// </remarks>
    public Task<ApiResult<PlayByPlay, NflV3PbpPlayByPlayByTeamLiveFinalError>> NflV3PbpPlayByPlayByTeamLiveFinalAsResult(NflV3PbpPlayByPlayByTeamLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlay/{season}/{week}/{hometeam}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("hometeam", request.Hometeam),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayByTeamLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3PbpPlayByPlayFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by team.
    /// </remarks>
    public Task<PlayByPlay> NflV3PbpPlayByPlayFinal(NflV3PbpPlayByPlayFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlayFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayByPlay"/> of <see cref="NflV3PbpPlayByPlayFinalError"/> instance.</returns>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by team.
    /// </remarks>
    public Task<ApiResult<PlayByPlay, NflV3PbpPlayByPlayFinalError>> NflV3PbpPlayByPlayFinalAsResult(NflV3PbpPlayByPlayFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlayFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3PbpPlayByPlayLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by game.
    /// </remarks>
    public Task<PlayByPlay> NflV3PbpPlayByPlayLiveFinal(NflV3PbpPlayByPlayLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlay/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayByPlay"/> of <see cref="NflV3PbpPlayByPlayLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by game.
    /// </remarks>
    public Task<ApiResult<PlayByPlay, NflV3PbpPlayByPlayLiveFinalError>> NflV3PbpPlayByPlayLiveFinalAsResult(NflV3PbpPlayByPlayLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlay/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3PbpPlayByPlayDeltaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all play-by-plays for a given season and week, but only returnsplays that have changed in the last X minutes as specified in your API call. by definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<PlayByPlay>> NflV3PbpPlayByPlayDelta(NflV3PbpPlayByPlayDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlayDelta/{season}/{week}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlay>>(),
            NflV3PbpPlayByPlayDeltaError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlay"/> of <see cref="NflV3PbpPlayByPlayDeltaError"/> instance.</returns>
    /// <remarks>
    /// This method returns all play-by-plays for a given season and week, but only returnsplays that have changed in the last X minutes as specified in your API call. by definition this is a live endpoint, not final.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayByPlay>, NflV3PbpPlayByPlayDeltaError>> NflV3PbpPlayByPlayDeltaAsResult(NflV3PbpPlayByPlayDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/pbp/{format}/PlayByPlayDelta/{season}/{week}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlay>>(),
            NflV3PbpPlayByPlayDeltaError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3PbpPlayByPlaySimulationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets simulated live play-by-play of NFL games, covering the Conference Championship games on January 21, 2018.
    /// </remarks>
    public Task<IReadOnlyList<PlayByPlay>> NflV3PbpPlayByPlaySimulation(NflV3PbpPlayByPlaySimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/pbp/{format}/SimulatedPlayByPlay/{numberofplays}"),
            [new TemplateParam("format", request.Format), new TemplateParam("numberofplays", request.Numberofplays)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlay>>(),
            NflV3PbpPlayByPlaySimulationError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlay"/> of <see cref="NflV3PbpPlayByPlaySimulationError"/> instance.</returns>
    /// <remarks>
    /// Gets simulated live play-by-play of NFL games, covering the Conference Championship games on January 21, 2018.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayByPlay>, NflV3PbpPlayByPlaySimulationError>> NflV3PbpPlayByPlaySimulationAsResult(NflV3PbpPlayByPlaySimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/pbp/{format}/SimulatedPlayByPlay/{numberofplays}"),
            [new TemplateParam("format", request.Format), new TemplateParam("numberofplays", request.Numberofplays)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlay>>(),
            NflV3PbpPlayByPlaySimulationError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
