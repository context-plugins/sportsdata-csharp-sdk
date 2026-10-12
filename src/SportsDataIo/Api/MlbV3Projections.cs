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
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamDepthChart1"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsDepthChartsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Depth Charts for all active MLB teams.
    /// </remarks>
    public Task<IReadOnlyList<TeamDepthChart1>> MlbV3ProjectionsDepthCharts(MlbV3ProjectionsDepthChartsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/DepthCharts"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamDepthChart1>>(),
            MlbV3ProjectionsDepthChartsError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DfsSlateWithOwnershipProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<DfsSlateWithOwnershipProjection> MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlate(MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("slateId", request.SlateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjection>(),
            MlbV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateWithOwnershipProjection>> MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcoming(MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjection>>(),
            MlbV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsDfsSlatesByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS projections.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlate>> MlbV3ProjectionsDfsSlatesByDate(MlbV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlate>>(),
            MlbV3ProjectionsDfsSlatesByDateError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured MLB players, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<Player2>> MlbV3ProjectionsPlayerDetailsByInjured(MlbV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player2>>(),
            MlbV3ProjectionsPlayerDetailsByInjuredError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsProjectedPlayerGameStatsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjection2>> MlbV3ProjectionsProjectedPlayerGameStatsByDate(MlbV3ProjectionsProjectedPlayerGameStatsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/PlayerGameProjectionStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection2>>(),
            MlbV3ProjectionsProjectedPlayerGameStatsByDateError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats With ADP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjection2"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including average draft position, for all active players for the season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonProjection2>> MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdp(MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/PlayerSeasonProjectionStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjection2>>(),
            MlbV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Starting Lineups - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StartingLineups1"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MlbV3ProjectionsStartingLineupsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns both projected and confirmed starting lineups for all games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<StartingLineups1>> MlbV3ProjectionsStartingLineupsByDate(MlbV3ProjectionsStartingLineupsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mlb/projections/{format}/StartingLineupsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StartingLineups1>>(),
            MlbV3ProjectionsStartingLineupsByDateError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);
}
