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
using SportsDataIo.Requests.SoccerV4Headshots;

namespace SportsDataIo.Api;

public sealed class SoccerV4Headshots
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SoccerV4Headshots(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Headshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="HeadshotSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4HeadshotsHeadshotsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// USA Today/IMAGN cropped action headshots for all active MLS players only, delivered shortly after the season starts.
    /// </remarks>
    public Task<IReadOnlyList<HeadshotSoccerApi>> SoccerV4HeadshotsHeadshots(SoccerV4HeadshotsHeadshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/headshots/{format}/Headshots"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<HeadshotSoccerApi>>(),
            SoccerV4HeadshotsHeadshotsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Headshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="HeadshotSoccerApi"/> of <see cref="SoccerV4HeadshotsHeadshotsError"/> instance.</returns>
    /// <remarks>
    /// USA Today/IMAGN cropped action headshots for all active MLS players only, delivered shortly after the season starts.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<HeadshotSoccerApi>, SoccerV4HeadshotsHeadshotsError>> SoccerV4HeadshotsHeadshotsAsResult(SoccerV4HeadshotsHeadshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/headshots/{format}/Headshots"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<HeadshotSoccerApi>>(),
            SoccerV4HeadshotsHeadshotsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
