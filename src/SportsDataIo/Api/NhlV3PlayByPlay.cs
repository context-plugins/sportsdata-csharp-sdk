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
using SportsDataIo.Requests.NhlV3PlayByPlay;

namespace SportsDataIo.Api;

public sealed class NhlV3PlayByPlay
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NhlV3PlayByPlay(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Play By Play [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlayNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3PbpPlayByPlayFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by game.
    /// </remarks>
    public Task<PlayByPlayNhlApi> NhlV3PbpPlayByPlayFinal(NhlV3PbpPlayByPlayFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/pbp/{format}/PlayByPlayFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlayNhlApi>(),
            NhlV3PbpPlayByPlayFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayByPlayNhlApi"/> of <see cref="NhlV3PbpPlayByPlayFinalError"/> instance.</returns>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by game.
    /// </remarks>
    public Task<ApiResult<PlayByPlayNhlApi, NhlV3PbpPlayByPlayFinalError>> NhlV3PbpPlayByPlayFinalAsResult(NhlV3PbpPlayByPlayFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/pbp/{format}/PlayByPlayFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlayNhlApi>(),
            NhlV3PbpPlayByPlayFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlayNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3PbpPlayByPlayLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by game.
    /// </remarks>
    public Task<PlayByPlayNhlApi> NhlV3PbpPlayByPlayLiveFinal(NhlV3PbpPlayByPlayLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/pbp/{format}/PlayByPlay/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlayNhlApi>(),
            NhlV3PbpPlayByPlayLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayByPlayNhlApi"/> of <see cref="NhlV3PbpPlayByPlayLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by game.
    /// </remarks>
    public Task<ApiResult<PlayByPlayNhlApi, NhlV3PbpPlayByPlayLiveFinalError>> NhlV3PbpPlayByPlayLiveFinalAsResult(NhlV3PbpPlayByPlayLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/pbp/{format}/PlayByPlay/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlayNhlApi>(),
            NhlV3PbpPlayByPlayLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlayNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3PbpPlayByPlayDeltaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all play-by-plays for a given season and week, but only returns plays that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<PlayByPlayNhlApi>> NhlV3PbpPlayByPlayDelta(NhlV3PbpPlayByPlayDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/pbp/{format}/PlayByPlayDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlayNhlApi>>(),
            NhlV3PbpPlayByPlayDeltaError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlayNhlApi"/> of <see cref="NhlV3PbpPlayByPlayDeltaError"/> instance.</returns>
    /// <remarks>
    /// This method returns all play-by-plays for a given season and week, but only returns plays that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayByPlayNhlApi>, NhlV3PbpPlayByPlayDeltaError>> NhlV3PbpPlayByPlayDeltaAsResult(NhlV3PbpPlayByPlayDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/pbp/{format}/PlayByPlayDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlayNhlApi>>(),
            NhlV3PbpPlayByPlayDeltaError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
