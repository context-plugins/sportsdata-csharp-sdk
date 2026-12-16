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
using SportsDataIo.Requests.NflV3Projections;

namespace SportsDataIo.Api;

public sealed class NflV3Projections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NflV3Projections(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DfsSlateWithOwnershipProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<DfsSlateWithOwnershipProjection> NflV3ProjectionsDfsSlateOwnershipProjectionsBySlate(NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("slateId", request.SlateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjection>(),
            NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - by Slate
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="DfsSlateWithOwnershipProjection"/> of <see cref="NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError"/> instance.</returns>
    /// <remarks>
    /// Slate Ownership Projections for a specific slate. Projections are for Guaranteed Prize Pool (GPP) format ownership. Will return an empty list if the slate is not yet projected or not a slate we have projections for.
    /// </remarks>
    public Task<ApiResult<DfsSlateWithOwnershipProjection, NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError>> NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateAsResult(NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/DfsSlateOwnershipProjectionsBySlateID/{slateId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("slateId", request.SlateId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DfsSlateWithOwnershipProjection>(),
            NflV3ProjectionsDfsSlateOwnershipProjectionsBySlateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlateWithOwnershipProjection>> NflV3ProjectionsDfsSlateOwnershipProjectionsUpcoming(NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjection>>(),
            NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slate Ownership Projections - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlateWithOwnershipProjection"/> of <see cref="NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS Slates which have not yet started for which we have DFS Ownership projections.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlateWithOwnershipProjection>, NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError>> NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingAsResult(NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/UpcomingDfsSlateOwnershipProjections"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlateWithOwnershipProjection>>(),
            NflV3ProjectionsDfsSlateOwnershipProjectionsUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsDfsSlatesByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS slates, including eligible games, positions, captain mode, players and salaries, for a given date.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlate>> NflV3ProjectionsDfsSlatesByDate(NflV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlate>>(),
            NflV3ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlate"/> of <see cref="NflV3ProjectionsDfsSlatesByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS slates, including eligible games, positions, captain mode, players and salaries, for a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlate>, NflV3ProjectionsDfsSlatesByDateError>> NflV3ProjectionsDfsSlatesByDateAsResult(NflV3ProjectionsDfsSlatesByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlate>>(),
            NflV3ProjectionsDfsSlatesByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlate"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsDfsSlatesByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS slates, including eligible games, positions, captain mode, players and salaries, for a given week.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlate>> NflV3ProjectionsDfsSlatesByWeek(NflV3ProjectionsDfsSlatesByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/DfsSlatesByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlate>>(),
            NflV3ProjectionsDfsSlatesByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// DFS Slates - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlate"/> of <see cref="NflV3ProjectionsDfsSlatesByWeekError"/> instance.</returns>
    /// <remarks>
    /// Returns DFS slates, including eligible games, positions, captain mode, players and salaries, for a given week.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<DfsSlate>, NflV3ProjectionsDfsSlatesByWeekError>> NflV3ProjectionsDfsSlatesByWeekAsResult(NflV3ProjectionsDfsSlatesByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/DfsSlatesByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlate>>(),
            NflV3ProjectionsDfsSlatesByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// IDP Projected Player Game Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Individual Defensive Player (IDP stats, including DFS salary information and injuries, for fantasy players, called by team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjection>> NflV3ProjectionsIdpProjectedPlayerGameStatsByTeam(NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/IdpPlayerGameProjectionStatsByTeam/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection>>(),
            NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// IDP Projected Player Game Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection"/> of <see cref="NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Individual Defensive Player (IDP stats, including DFS salary information and injuries, for fantasy players, called by team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameProjection>, NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError>> NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamAsResult(NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/IdpPlayerGameProjectionStatsByTeam/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection>>(),
            NflV3ProjectionsIdpProjectedPlayerGameStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// IDP Projected Player Game Stats - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Individual Defensive Player (IDP stats, including DFS salary information and injuries, for fantasy players, called by week.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjection>> NflV3ProjectionsIdpProjectedPlayerGameStatsByWeek(NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/IdpPlayerGameProjectionStatsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection>>(),
            NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// IDP Projected Player Game Stats - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection"/> of <see cref="NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError"/> instance.</returns>
    /// <remarks>
    /// Individual Defensive Player (IDP stats, including DFS salary information and injuries, for fantasy players, called by week.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameProjection>, NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError>> NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekAsResult(NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/IdpPlayerGameProjectionStatsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection>>(),
            NflV3ProjectionsIdpProjectedPlayerGameStatsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured NFL players, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<Player>> NflV3ProjectionsPlayerDetailsByInjured(NflV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player>>(),
            NflV3ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player"/> of <see cref="NflV3ProjectionsPlayerDetailsByInjuredError"/> instance.</returns>
    /// <remarks>
    /// This endpoint provides all currently injured NFL players, along with injury details.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Player>, NflV3ProjectionsPlayerDetailsByInjuredError>> NflV3ProjectionsPlayerDetailsByInjuredAsResult(NflV3ProjectionsPlayerDetailsByInjuredRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player>>(),
            NflV3ProjectionsPlayerDetailsByInjuredError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Fantasy Defense Game Stats With DFS Salaries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyDefenseGameProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information, for all fantasy defense teams. Called by season and week. Does not contain Individual Defensive Players (IDP), which have their own endpoint.
    /// </remarks>
    public Task<IReadOnlyList<FantasyDefenseGameProjection>> NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalaries(NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/FantasyDefenseProjectionsByGame/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyDefenseGameProjection>>(),
            NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Fantasy Defense Game Stats With DFS Salaries
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyDefenseGameProjection"/> of <see cref="NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information, for all fantasy defense teams. Called by season and week. Does not contain Individual Defensive Players (IDP), which have their own endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FantasyDefenseGameProjection>, NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError>> NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesAsResult(NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/FantasyDefenseProjectionsByGame/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyDefenseGameProjection>>(),
            NflV3ProjectionsProjectedFantasyDefenseGameStatsWithDfsSalariesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Fantasy Defense Season Stats With ADP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyDefenseSeasonProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including average draft position, for all fantasy defense teams for the season. Does not contain Individual Defensive Players (IDP), which have their own endpoint.
    /// </remarks>
    public Task<IReadOnlyList<FantasyDefenseSeasonProjection>> NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdp(NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/FantasyDefenseProjectionsBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyDefenseSeasonProjection>>(),
            NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Fantasy Defense Season Stats With ADP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyDefenseSeasonProjection"/> of <see cref="NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including average draft position, for all fantasy defense teams for the season. Does not contain Individual Defensive Players (IDP), which have their own endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FantasyDefenseSeasonProjection>, NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError>> NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpAsResult(NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/FantasyDefenseProjectionsBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyDefenseSeasonProjection>>(),
            NflV3ProjectionsProjectedFantasyDefenseSeasonStatsWithAdpError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsProjectedPlayerGameStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, for a given game, called by team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjection>> NflV3ProjectionsProjectedPlayerGameStatsByTeam(NflV3ProjectionsProjectedPlayerGameStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/PlayerGameProjectionStatsByTeam/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection>>(),
            NflV3ProjectionsProjectedPlayerGameStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection"/> of <see cref="NflV3ProjectionsProjectedPlayerGameStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, for a given game, called by team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameProjection>, NflV3ProjectionsProjectedPlayerGameStatsByTeamError>> NflV3ProjectionsProjectedPlayerGameStatsByTeamAsResult(NflV3ProjectionsProjectedPlayerGameStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/PlayerGameProjectionStatsByTeam/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection>>(),
            NflV3ProjectionsProjectedPlayerGameStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsProjectedPlayerGameStatsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by week.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjection>> NflV3ProjectionsProjectedPlayerGameStatsByWeek(NflV3ProjectionsProjectedPlayerGameStatsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/PlayerGameProjectionStatsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection>>(),
            NflV3ProjectionsProjectedPlayerGameStatsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Game Stats - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection"/> of <see cref="NflV3ProjectionsProjectedPlayerGameStatsByWeekError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by week.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameProjection>, NflV3ProjectionsProjectedPlayerGameStatsByWeekError>> NflV3ProjectionsProjectedPlayerGameStatsByWeekAsResult(NflV3ProjectionsProjectedPlayerGameStatsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/PlayerGameProjectionStatsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection>>(),
            NflV3ProjectionsProjectedPlayerGameStatsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats With ADP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections on a season-long basis, including Average Draft Position (ADP), for fantasy players, for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonProjection>> NflV3ProjectionsProjectedPlayerSeasonStatsWithAdp(NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/PlayerSeasonProjectionStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjection>>(),
            NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats With ADP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjection"/> of <see cref="NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections on a season-long basis, including Average Draft Position (ADP), for fantasy players, for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonProjection>, NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError>> NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpAsResult(NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/PlayerSeasonProjectionStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjection>>(),
            NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats With ADP - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections on a season-long basis, including ADP, for fantasy players, for a given season and team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonProjection>> NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeam(NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/projections/{format}/PlayerSeasonProjectionStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjection>>(),
            NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Projected Player Season Stats With ADP - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjection"/> of <see cref="NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError"/> instance.</returns>
    /// <remarks>
    /// SportsDataIO's proprietary projections on a season-long basis, including ADP, for fantasy players, for a given season and team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonProjection>, NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError>> NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamAsResult(NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/projections/{format}/PlayerSeasonProjectionStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjection>>(),
            NflV3ProjectionsProjectedPlayerSeasonStatsWithAdpByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
