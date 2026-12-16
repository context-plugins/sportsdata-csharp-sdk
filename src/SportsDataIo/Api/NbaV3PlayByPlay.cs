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
using SportsDataIo.Requests.NbaV3PlayByPlay;

namespace SportsDataIo.Api;

public sealed class NbaV3PlayByPlay
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NbaV3PlayByPlay(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlayNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3PbpPlayByPlayFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by game.
    /// </remarks>
    public Task<PlayByPlayNbaApi> NbaV3PbpPlayByPlayFinal(NbaV3PbpPlayByPlayFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/pbp/{format}/PlayByPlayFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlayNbaApi>(),
            NbaV3PbpPlayByPlayFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayByPlayNbaApi"/> of <see cref="NbaV3PbpPlayByPlayFinalError"/> instance.</returns>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by game.
    /// </remarks>
    public Task<ApiResult<PlayByPlayNbaApi, NbaV3PbpPlayByPlayFinalError>> NbaV3PbpPlayByPlayFinalAsResult(NbaV3PbpPlayByPlayFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/pbp/{format}/PlayByPlayFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlayNbaApi>(),
            NbaV3PbpPlayByPlayFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlayNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3PbpPlayByPlayLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by game.
    /// </remarks>
    public Task<PlayByPlayNbaApi> NbaV3PbpPlayByPlayLiveFinal(NbaV3PbpPlayByPlayLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/pbp/{format}/PlayByPlay/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlayNbaApi>(),
            NbaV3PbpPlayByPlayLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="PlayByPlayNbaApi"/> of <see cref="NbaV3PbpPlayByPlayLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by game.
    /// </remarks>
    public Task<ApiResult<PlayByPlayNbaApi, NbaV3PbpPlayByPlayLiveFinalError>> NbaV3PbpPlayByPlayLiveFinalAsResult(NbaV3PbpPlayByPlayLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/pbp/{format}/PlayByPlay/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlayNbaApi>(),
            NbaV3PbpPlayByPlayLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlayNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3PbpPlayByPlayDeltaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all play-by-plays for a given season and week, but only returns plays that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<PlayByPlayNbaApi>> NbaV3PbpPlayByPlayDelta(NbaV3PbpPlayByPlayDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/pbp/{format}/PlayByPlayDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlayNbaApi>>(),
            NbaV3PbpPlayByPlayDeltaError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlayNbaApi"/> of <see cref="NbaV3PbpPlayByPlayDeltaError"/> instance.</returns>
    /// <remarks>
    /// This method returns all play-by-plays for a given season and week, but only returns plays that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayByPlayNbaApi>, NbaV3PbpPlayByPlayDeltaError>> NbaV3PbpPlayByPlayDeltaAsResult(NbaV3PbpPlayByPlayDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/pbp/{format}/PlayByPlayDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlayNbaApi>>(),
            NbaV3PbpPlayByPlayDeltaError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
