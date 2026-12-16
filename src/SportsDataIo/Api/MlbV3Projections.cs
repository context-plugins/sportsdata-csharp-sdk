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
using SportsDataIo.Requests.MlbV3Projections;

namespace SportsDataIo.Api;

public sealed class MlbV3Projections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MlbV3Projections(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Depth Charts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamDepthChartMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsDepthChartsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Depth Charts for all active MLB teams.
    /// </remarks>
    public Task<IReadOnlyList<TeamDepthChartMlbApi>> MlbV3ProjectionsDepthCharts(MlbV3ProjectionsDepthChartsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/DepthCharts"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamDepthChartMlbApi>>(),
            MlbV3ProjectionsDepthChartsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Depth Charts
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamDepthChartMlbApi"/> of <see cref="MlbV3ProjectionsDepthChartsError"/> instance.</returns>
    /// <remarks>
    /// Returns Depth Charts for all active MLB teams.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamDepthChartMlbApi>, MlbV3ProjectionsDepthChartsError>> MlbV3ProjectionsDepthChartsAsResult(MlbV3ProjectionsDepthChartsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/projections/{format}/DepthCharts"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamDepthChartMlbApi>>(),
            MlbV3ProjectionsDepthChartsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DfsSlateWithOwnershipProjectionMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<DfsSlateWithOwnershipProjectionMlbApi> MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate(MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("slateId", request.SlateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjectionMlbApi>(),
            MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DfsSlateWithOwnershipProjectionMlbApi"/> of <see cref="MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError"/> instance.</returns>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<ApiResult<DfsSlateWithOwnershipProjectionMlbApi, MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>> MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateAsResult(MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/projections/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("slateId", request.SlateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjectionMlbApi>(),
            MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjectionMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateWithOwnershipProjectionMlbApi>> MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming(MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjectionMlbApi>>(),
            MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjectionMlbApi"/> of <see cref="MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateWithOwnershipProjectionMlbApi>, MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>> MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingAsResult(MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/projections/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjectionMlbApi>>(),
            MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsDfsSlatesByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS projections.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateMlbApi>> MlbV3ProjectionsDfsSlatesByDate(MlbV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateMlbApi>>(),
            MlbV3ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateMlbApi"/> of <see cref="MlbV3ProjectionsDfsSlatesByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS projections.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateMlbApi>, MlbV3ProjectionsDfsSlatesByDateError>> MlbV3ProjectionsDfsSlatesByDateAsResult(MlbV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateMlbApi>>(),
            MlbV3ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured MLB players, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<PlayerMlbApi>> MlbV3ProjectionsPlayerDetailsByInjured(MlbV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerMlbApi>>(),
            MlbV3ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerMlbApi"/> of <see cref="MlbV3ProjectionsPlayerDetailsByInjuredError"/> instance.</returns>
    /// <remarks>
    /// This endpoint provides all currently injured MLB players, along with injury details.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerMlbApi>, MlbV3ProjectionsPlayerDetailsByInjuredError>> MlbV3ProjectionsPlayerDetailsByInjuredAsResult(MlbV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerMlbApi>>(),
            MlbV3ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjectionMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsProjectedPlayerGameStatsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjectionMlbApi>> MlbV3ProjectionsProjectedPlayerGameStatsByDate(MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/PlayerGameProjectionStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjectionMlbApi>>(),
            MlbV3ProjectionsProjectedPlayerGameStatsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjectionMlbApi"/> of <see cref="MlbV3ProjectionsProjectedPlayerGameStatsByDateError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameProjectionMlbApi>, MlbV3ProjectionsProjectedPlayerGameStatsByDateError>> MlbV3ProjectionsProjectedPlayerGameStatsByDateAsResult(MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/projections/{format}/PlayerGameProjectionStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjectionMlbApi>>(),
            MlbV3ProjectionsProjectedPlayerGameStatsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats With ADP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjectionMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including average draft position, for all active players for the season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonProjectionMlbApi>> MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdp(MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/PlayerSeasonProjectionStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjectionMlbApi>>(),
            MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats With ADP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjectionMlbApi"/> of <see cref="MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including average draft position, for all active players for the season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonProjectionMlbApi>, MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>> MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpAsResult(MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/projections/{format}/PlayerSeasonProjectionStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjectionMlbApi>>(),
            MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting Lineups - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StartingLineupsMlbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsStartingLineupsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns both projected and confirmed starting lineups for all games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<StartingLineupsMlbApi>> MlbV3ProjectionsStartingLineupsByDate(MlbV3ProjectionsStartingLineupsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/StartingLineupsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StartingLineupsMlbApi>>(),
            MlbV3ProjectionsStartingLineupsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting Lineups - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StartingLineupsMlbApi"/> of <see cref="MlbV3ProjectionsStartingLineupsByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns both projected and confirmed starting lineups for all games on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<StartingLineupsMlbApi>, MlbV3ProjectionsStartingLineupsByDateError>> MlbV3ProjectionsStartingLineupsByDateAsResult(MlbV3ProjectionsStartingLineupsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mlb/projections/{format}/StartingLineupsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StartingLineupsMlbApi>>(),
            MlbV3ProjectionsStartingLineupsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
