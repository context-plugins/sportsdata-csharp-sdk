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
using SportsDataIo.Requests.NhlV3Projections;

namespace SportsDataIo.Api;

public sealed class NhlV3Projections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NhlV3Projections(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ProjectionsDfsSlatesByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started, with their player and salary information.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateNhlApi>> NhlV3ProjectionsDfsSlatesByDate(NhlV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateNhlApi>>(),
            NhlV3ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateNhlApi"/> of <see cref="NhlV3ProjectionsDfsSlatesByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS Slates which have not yet started, with their player and salary information.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateNhlApi>, NhlV3ProjectionsDfsSlatesByDateError>> NhlV3ProjectionsDfsSlatesByDateAsResult(NhlV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateNhlApi>>(),
            NhlV3ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ProjectionsPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured NHL players, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<PlayerNhlApi>> NhlV3ProjectionsPlayerDetailsByInjured(NhlV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNhlApi>>(),
            NhlV3ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNhlApi"/> of <see cref="NhlV3ProjectionsPlayerDetailsByInjuredError"/> instance.</returns>
    /// <remarks>
    /// This endpoint provides all currently injured NHL players, along with injury details.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerNhlApi>, NhlV3ProjectionsPlayerDetailsByInjuredError>> NhlV3ProjectionsPlayerDetailsByInjuredAsResult(NhlV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNhlApi>>(),
            NhlV3ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjectionNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ProjectionsProjectedPlayerGameStatsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjectionNhlApi>> NhlV3ProjectionsProjectedPlayerGameStatsByDate(NhlV3ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/projections/{format}/PlayerGameProjectionStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjectionNhlApi>>(),
            NhlV3ProjectionsProjectedPlayerGameStatsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjectionNhlApi"/> of <see cref="NhlV3ProjectionsProjectedPlayerGameStatsByDateError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameProjectionNhlApi>, NhlV3ProjectionsProjectedPlayerGameStatsByDateError>> NhlV3ProjectionsProjectedPlayerGameStatsByDateAsResult(NhlV3ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/projections/{format}/PlayerGameProjectionStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjectionNhlApi>>(),
            NhlV3ProjectionsProjectedPlayerGameStatsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting Goaltenders - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StartingGoaltenders"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3ProjectionsStartingGoaltendersByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides the projected and confirmed starting goaltenders for NHL games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<StartingGoaltenders>> NhlV3ProjectionsStartingGoaltendersByDate(NhlV3ProjectionsStartingGoaltendersByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/projections/{format}/StartingGoaltendersByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StartingGoaltenders>>(),
            NhlV3ProjectionsStartingGoaltendersByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting Goaltenders - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StartingGoaltenders"/> of <see cref="NhlV3ProjectionsStartingGoaltendersByDateError"/> instance.</returns>
    /// <remarks>
    /// This endpoint provides the projected and confirmed starting goaltenders for NHL games on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<StartingGoaltenders>, NhlV3ProjectionsStartingGoaltendersByDateError>> NhlV3ProjectionsStartingGoaltendersByDateAsResult(NhlV3ProjectionsStartingGoaltendersByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/projections/{format}/StartingGoaltendersByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StartingGoaltenders>>(),
            NhlV3ProjectionsStartingGoaltendersByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
