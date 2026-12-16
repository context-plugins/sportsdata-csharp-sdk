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
using SportsDataIo.Requests.NbaV3Projections;

namespace SportsDataIo.Api;

public sealed class NbaV3Projections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NbaV3Projections(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3ProjectionsDfsSlatesByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started, with their player and salary information.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateNbaApi>> NbaV3ProjectionsDfsSlatesByDate(NbaV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateNbaApi>>(),
            NbaV3ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateNbaApi"/> of <see cref="NbaV3ProjectionsDfsSlatesByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS Slates which have not yet started, with their player and salary information.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateNbaApi>, NbaV3ProjectionsDfsSlatesByDateError>> NbaV3ProjectionsDfsSlatesByDateAsResult(NbaV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateNbaApi>>(),
            NbaV3ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3ProjectionsPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured NBA players, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<PlayerNbaApi>> NbaV3ProjectionsPlayerDetailsByInjured(NbaV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNbaApi>>(),
            NbaV3ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerNbaApi"/> of <see cref="NbaV3ProjectionsPlayerDetailsByInjuredError"/> instance.</returns>
    /// <remarks>
    /// This endpoint provides all currently injured NBA players, along with injury details.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerNbaApi>, NbaV3ProjectionsPlayerDetailsByInjuredError>> NbaV3ProjectionsPlayerDetailsByInjuredAsResult(NbaV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerNbaApi>>(),
            NbaV3ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjectionNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3ProjectionsProjectedPlayerGameStatsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjectionNbaApi>> NbaV3ProjectionsProjectedPlayerGameStatsByDate(NbaV3ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/projections/{format}/PlayerGameProjectionStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjectionNbaApi>>(),
            NbaV3ProjectionsProjectedPlayerGameStatsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjectionNbaApi"/> of <see cref="NbaV3ProjectionsProjectedPlayerGameStatsByDateError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameProjectionNbaApi>, NbaV3ProjectionsProjectedPlayerGameStatsByDateError>> NbaV3ProjectionsProjectedPlayerGameStatsByDateAsResult(NbaV3ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/projections/{format}/PlayerGameProjectionStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjectionNbaApi>>(),
            NbaV3ProjectionsProjectedPlayerGameStatsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjectionNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3ProjectionsProjectedPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections for all active players for the season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonProjectionNbaApi>> NbaV3ProjectionsProjectedPlayerSeasonStats(NbaV3ProjectionsProjectedPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/projections/{format}/PlayerSeasonProjectionStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjectionNbaApi>>(),
            NbaV3ProjectionsProjectedPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjectionNbaApi"/> of <see cref="NbaV3ProjectionsProjectedPlayerSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections for all active players for the season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonProjectionNbaApi>, NbaV3ProjectionsProjectedPlayerSeasonStatsError>> NbaV3ProjectionsProjectedPlayerSeasonStatsAsResult(NbaV3ProjectionsProjectedPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/projections/{format}/PlayerSeasonProjectionStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjectionNbaApi>>(),
            NbaV3ProjectionsProjectedPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjectionNbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections for all active players for the season, called by team
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonProjectionNbaApi>> NbaV3ProjectionsProjectedPlayerSeasonStatsByTeam(NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/projections/{format}/PlayerSeasonProjectionStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjectionNbaApi>>(),
            NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjectionNbaApi"/> of <see cref="NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections for all active players for the season, called by team
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonProjectionNbaApi>, NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError>> NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamAsResult(NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/projections/{format}/PlayerSeasonProjectionStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjectionNbaApi>>(),
            NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting Lineups - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StartingLineups"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NbaV3ProjectionsStartingLineupsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides the projected &amp; confirmed starting lineups for NBA games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<StartingLineups>> NbaV3ProjectionsStartingLineupsByDate(NbaV3ProjectionsStartingLineupsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nba/projections/{format}/StartingLineupsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StartingLineups>>(),
            NbaV3ProjectionsStartingLineupsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting Lineups - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StartingLineups"/> of <see cref="NbaV3ProjectionsStartingLineupsByDateError"/> instance.</returns>
    /// <remarks>
    /// This endpoint provides the projected &amp; confirmed starting lineups for NBA games on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<StartingLineups>, NbaV3ProjectionsStartingLineupsByDateError>> NbaV3ProjectionsStartingLineupsByDateAsResult(NbaV3ProjectionsStartingLineupsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nba/projections/{format}/StartingLineupsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StartingLineups>>(),
            NbaV3ProjectionsStartingLineupsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
