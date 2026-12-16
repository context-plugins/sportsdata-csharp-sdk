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
using SportsDataIo.Requests.NbaV3Headshots;

namespace SportsDataIo.Api;

public sealed class NbaV3Headshots
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NbaV3Headshots(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="HeadshotNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3HeadshotsHeadshotsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Headshots
    /// </remarks>
    public Task<IReadOnlyList<HeadshotNbaApi>> NbaV3HeadshotsHeadshots(NbaV3HeadshotsHeadshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/headshots/{format}/Headshots"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<HeadshotNbaApi>>(),
            NbaV3HeadshotsHeadshotsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Headshots
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="HeadshotNbaApi"/> of <see cref="NbaV3HeadshotsHeadshotsError"/> instance.</returns>
    /// <remarks>
    /// Headshots
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<HeadshotNbaApi>, NbaV3HeadshotsHeadshotsError>> NbaV3HeadshotsHeadshotsAsResult(NbaV3HeadshotsHeadshotsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/headshots/{format}/Headshots"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<HeadshotNbaApi>>(),
            NbaV3HeadshotsHeadshotsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
