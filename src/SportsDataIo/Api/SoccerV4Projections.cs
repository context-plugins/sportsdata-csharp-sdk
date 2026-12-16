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
using SportsDataIo.Requests.SoccerV4Projections;

namespace SportsDataIo.Api;

public sealed class SoccerV4Projections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SoccerV4Projections(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ProjectionsDfsSlatesByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started, with their player and salary information.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateSoccerApi>> SoccerV4ProjectionsDfsSlatesByDate(SoccerV4ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/projections/{format}/DfsSlatesByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateSoccerApi>>(),
            SoccerV4ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateSoccerApi"/> of <see cref="SoccerV4ProjectionsDfsSlatesByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS Slates which have not yet started, with their player and salary information.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateSoccerApi>, SoccerV4ProjectionsDfsSlatesByDateError>> SoccerV4ProjectionsDfsSlatesByDateAsResult(SoccerV4ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/projections/{format}/DfsSlatesByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateSoccerApi>>(),
            SoccerV4ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ProjectionsPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured soccer players by competition, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSoccerApi>> SoccerV4ProjectionsPlayerDetailsByInjured(SoccerV4ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/projections/{format}/InjuredPlayers/{competition}"),
            [new TemplateParam("format", request.Format), new TemplateParam("competition", request.Competition)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSoccerApi>>(),
            SoccerV4ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSoccerApi"/> of <see cref="SoccerV4ProjectionsPlayerDetailsByInjuredError"/> instance.</returns>
    /// <remarks>
    /// This endpoint provides all currently injured soccer players by competition, along with injury details.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSoccerApi>, SoccerV4ProjectionsPlayerDetailsByInjuredError>> SoccerV4ProjectionsPlayerDetailsByInjuredAsResult(SoccerV4ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/projections/{format}/InjuredPlayers/{competition}"),
            [new TemplateParam("format", request.Format), new TemplateParam("competition", request.Competition)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSoccerApi>>(),
            SoccerV4ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjectionSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ProjectionsProjectedPlayerGameStatsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjectionSoccerApi>> SoccerV4ProjectionsProjectedPlayerGameStatsByDate(SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/projections/{format}/PlayerGameProjectionStatsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjectionSoccerApi>>(),
            SoccerV4ProjectionsProjectedPlayerGameStatsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjectionSoccerApi"/> of <see cref="SoccerV4ProjectionsProjectedPlayerGameStatsByDateError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameProjectionSoccerApi>, SoccerV4ProjectionsProjectedPlayerGameStatsByDateError>> SoccerV4ProjectionsProjectedPlayerGameStatsByDateAsResult(SoccerV4ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/projections/{format}/PlayerGameProjectionStatsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjectionSoccerApi>>(),
            SoccerV4ProjectionsProjectedPlayerGameStatsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upcoming DFS Slates - by Competition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns upcoming DFS Slates which have not yet started, with their player and salary information, by competition.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateSoccerApi>> SoccerV4ProjectionsUpcomingDfsSlatesByCompetition(SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/projections/{format}/UpcomingDfsSlatesByCompetition/{competition}"),
            [new TemplateParam("format", request.Format), new TemplateParam("competition", request.Competition)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateSoccerApi>>(),
            SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Upcoming DFS Slates - by Competition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateSoccerApi"/> of <see cref="SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError"/> instance.</returns>
    /// <remarks>
    /// Returns upcoming DFS Slates which have not yet started, with their player and salary information, by competition.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateSoccerApi>, SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError>> SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionAsResult(SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/projections/{format}/UpcomingDfsSlatesByCompetition/{competition}"),
            [new TemplateParam("format", request.Format), new TemplateParam("competition", request.Competition)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateSoccerApi>>(),
            SoccerV4ProjectionsUpcomingDfsSlatesByCompetitionError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
