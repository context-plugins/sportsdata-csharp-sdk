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
using SportsDataIo.Requests.MlbV3PlayByPlay;

namespace SportsDataIo.Api;

public sealed class MlbV3PlayByPlay
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MlbV3PlayByPlay(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Play By Play [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3PbpPlayByPlayFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by game.
    /// </remarks>
    public Task<PlayByPlay2> MlbV3PbpPlayByPlayFinal(MlbV3PbpPlayByPlayFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/pbp/{format}/PlayByPlayFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay2>(),
            MlbV3PbpPlayByPlayFinalError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3PbpPlayByPlayLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by game.
    /// </remarks>
    public Task<PlayByPlay2> MlbV3PbpPlayByPlayLiveFinal(MlbV3PbpPlayByPlayLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/pbp/{format}/PlayByPlay/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay2>(),
            MlbV3PbpPlayByPlayLiveFinalError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Play By Play Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlay2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3PbpPlayByPlayDeltaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all play-by-plays for a given season and week, but only returns plays that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<PlayByPlay2>> MlbV3PbpPlayByPlayDelta(MlbV3PbpPlayByPlayDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/pbp/{format}/PlayByPlayDelta/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlay2>>(),
            MlbV3PbpPlayByPlayDeltaError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);
}
