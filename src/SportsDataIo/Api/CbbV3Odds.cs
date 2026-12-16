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
using SportsDataIo.Requests.CbbV3Odds;

namespace SportsDataIo.Api;

public sealed class CbbV3Odds
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CbbV3Odds(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Alternate Market Pre-Game Odds - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsAlternateMarketPreGameOddsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds for games on a given date. This means odds such as 1st-half, rather than full game. Only returns the most recently seen odds, not-including line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsAlternateMarketPreGameOddsByDate(CbbV3OddsAlternateMarketPreGameOddsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/AlternateMarketGameOddsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsAlternateMarketPreGameOddsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Alternate Market Pre-Game Odds - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsAlternateMarketPreGameOddsByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns the non-full-game odds for games on a given date. This means odds such as 1st-half, rather than full game. Only returns the most recently seen odds, not-including line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsAlternateMarketPreGameOddsByDateError>> CbbV3OddsAlternateMarketPreGameOddsByDateAsResult(CbbV3OddsAlternateMarketPreGameOddsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/AlternateMarketGameOddsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsAlternateMarketPreGameOddsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Alternate Market Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsAlternateMarketPreGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds for games in a given GameID. This means odds such as 1st-half, rather than full game. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsAlternateMarketPreGameOddsLineMovement(CbbV3OddsAlternateMarketPreGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/AlternateMarketGameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsAlternateMarketPreGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Alternate Market Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsAlternateMarketPreGameOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Returns the non-full-game odds for games in a given GameID. This means odds such as 1st-half, rather than full game. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsAlternateMarketPreGameOddsLineMovementError>> CbbV3OddsAlternateMarketPreGameOddsLineMovementAsResult(CbbV3OddsAlternateMarketPreGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/AlternateMarketGameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsAlternateMarketPreGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingEventsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given date, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEventCbbApi>> CbbV3OddsBettingEventsByDate(CbbV3OddsBettingEventsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventCbbApi>>(),
            CbbV3OddsBettingEventsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventCbbApi"/> of <see cref="CbbV3OddsBettingEventsByDateError"/> instance.</returns>
    /// <remarks>
    /// The list of current BettingEvents for the given date, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventCbbApi>, CbbV3OddsBettingEventsByDateError>> CbbV3OddsBettingEventsByDateAsResult(CbbV3OddsBettingEventsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventCbbApi>>(),
            CbbV3OddsBettingEventsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingEventsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given season, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEventCbbApi>> CbbV3OddsBettingEventsBySeason(CbbV3OddsBettingEventsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventCbbApi>>(),
            CbbV3OddsBettingEventsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventCbbApi"/> of <see cref="CbbV3OddsBettingEventsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// The list of current BettingEvents for the given season, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventCbbApi>, CbbV3OddsBettingEventsBySeasonError>> CbbV3OddsBettingEventsBySeasonAsResult(CbbV3OddsBettingEventsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventCbbApi>>(),
            CbbV3OddsBettingEventsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingFuturesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement.
    /// </remarks>
    public Task<IReadOnlyList<BettingEventCbbApi>> CbbV3OddsBettingFuturesBySeason(CbbV3OddsBettingFuturesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingFuturesBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventCbbApi>>(),
            CbbV3OddsBettingFuturesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventCbbApi"/> of <see cref="CbbV3OddsBettingFuturesBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventCbbApi>, CbbV3OddsBettingFuturesBySeasonError>> CbbV3OddsBettingFuturesBySeasonAsResult(CbbV3OddsBettingFuturesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingFuturesBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventCbbApi>>(),
            CbbV3OddsBettingFuturesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingFuturesBySeasonSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingEventCbbApi>> CbbV3OddsBettingFuturesBySeasonSportsbookGroup(CbbV3OddsBettingFuturesBySeasonSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingFuturesBySeason/{season}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventCbbApi>>(),
            CbbV3OddsBettingFuturesBySeasonSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventCbbApi"/> of <see cref="CbbV3OddsBettingFuturesBySeasonSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventCbbApi>, CbbV3OddsBettingFuturesBySeasonSportsbookGroupError>> CbbV3OddsBettingFuturesBySeasonSportsbookGroupAsResult(CbbV3OddsBettingFuturesBySeasonSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingFuturesBySeason/{season}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventCbbApi>>(),
            CbbV3OddsBettingFuturesBySeasonSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<BettingMarketCbbApi> CbbV3OddsBettingMarket(CbbV3OddsBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketCbbApi>(),
            CbbV3OddsBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingMarketError"/> instance.</returns>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<ApiResult<BettingMarketCbbApi, CbbV3OddsBettingMarketError>> CbbV3OddsBettingMarketAsResult(CbbV3OddsBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketCbbApi>(),
            CbbV3OddsBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarketCbbApi> CbbV3OddsBettingMarketSportsbookGroup(CbbV3OddsBettingMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketCbbApi>(),
            CbbV3OddsBettingMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingMarketSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<BettingMarketCbbApi, CbbV3OddsBettingMarketSportsbookGroupError>> CbbV3OddsBettingMarketSportsbookGroupAsResult(CbbV3OddsBettingMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketCbbApi>(),
            CbbV3OddsBettingMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMarketsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketCbbApi>> CbbV3OddsBettingMarketsByEvent(CbbV3OddsBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingMarketsByEventError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByEventError>> CbbV3OddsBettingMarketsByEventAsResult(CbbV3OddsBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMarketsByEventSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketCbbApi>> CbbV3OddsBettingMarketsByEventSportsbookGroup(CbbV3OddsBettingMarketsByEventSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByEventSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingMarketsByEventSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByEventSportsbookGroupError>> CbbV3OddsBettingMarketsByEventSportsbookGroupAsResult(CbbV3OddsBettingMarketsByEventSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByEventSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMarketsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketCbbApi>> CbbV3OddsBettingMarketsByGame(CbbV3OddsBettingMarketsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketsByGameID/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingMarketsByGameError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByGameError>> CbbV3OddsBettingMarketsByGameAsResult(CbbV3OddsBettingMarketsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketsByGameID/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMarketsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketCbbApi>> CbbV3OddsBettingMarketsByGameSportsbookGroup(CbbV3OddsBettingMarketsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketsByGameID/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingMarketsByGameSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByGameSportsbookGroupError>> CbbV3OddsBettingMarketsByGameSportsbookGroupAsResult(CbbV3OddsBettingMarketsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketsByGameID/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMarketsByMarketTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketCbbApi>> CbbV3OddsBettingMarketsByMarketType(CbbV3OddsBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingMarketsByMarketTypeError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByMarketTypeError>> CbbV3OddsBettingMarketsByMarketTypeAsResult(CbbV3OddsBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketCbbApi>> CbbV3OddsBettingMarketsByMarketTypeSportsbookGroup(CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v3/cbb/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/v3/cbb/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingEntityMetadataCollectionCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<BettingEntityMetadataCollectionCbbApi> CbbV3OddsBettingMetadata(CbbV3OddsBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollectionCbbApi>(),
            CbbV3OddsBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingEntityMetadataCollectionCbbApi"/> of <see cref="CbbV3OddsBettingMetadataError"/> instance.</returns>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<ApiResult<BettingEntityMetadataCollectionCbbApi, CbbV3OddsBettingMetadataError>> CbbV3OddsBettingMetadataAsResult(CbbV3OddsBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollectionCbbApi>(),
            CbbV3OddsBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingPlayerPropsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketCbbApi>> CbbV3OddsBettingPlayerPropsByGame(CbbV3OddsBettingPlayerPropsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingPlayerPropsByGameID/{gameId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameId", request.GameId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingPlayerPropsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingPlayerPropsByGameError"/> instance.</returns>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingPlayerPropsByGameError>> CbbV3OddsBettingPlayerPropsByGameAsResult(CbbV3OddsBettingPlayerPropsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingPlayerPropsByGameID/{gameId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameId", request.GameId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingPlayerPropsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketCbbApi>> CbbV3OddsBettingPlayerPropsByGameSportsbookGroup(CbbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingPlayerPropsByGameID/{gameId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameId", request.GameId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketCbbApi"/> of <see cref="CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketCbbApi>, CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError>> CbbV3OddsBettingPlayerPropsByGameSportsbookGroupAsResult(CbbV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingPlayerPropsByGameID/{gameId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameId", request.GameId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketCbbApi>>(),
            CbbV3OddsBettingPlayerPropsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Results - by Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketResultCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingResultsByMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost.
    /// </remarks>
    public Task<BettingMarketResultCbbApi> CbbV3OddsBettingResultsByMarket(CbbV3OddsBettingResultsByMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketResults/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResultCbbApi>(),
            CbbV3OddsBettingResultsByMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Results - by Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketResultCbbApi"/> of <see cref="CbbV3OddsBettingResultsByMarketError"/> instance.</returns>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost.
    /// </remarks>
    public Task<ApiResult<BettingMarketResultCbbApi, CbbV3OddsBettingResultsByMarketError>> CbbV3OddsBettingResultsByMarketAsResult(CbbV3OddsBettingResultsByMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingMarketResults/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResultCbbApi>(),
            CbbV3OddsBettingResultsByMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Results - by Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketResultCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingResultsByMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarketResultCbbApi> CbbV3OddsBettingResultsByMarketSportsbookGroup(CbbV3OddsBettingResultsByMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingResultsByMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResultCbbApi>(),
            CbbV3OddsBettingResultsByMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Results - by Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketResultCbbApi"/> of <see cref="CbbV3OddsBettingResultsByMarketSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<BettingMarketResultCbbApi, CbbV3OddsBettingResultsByMarketSportsbookGroupError>> CbbV3OddsBettingResultsByMarketSportsbookGroupAsResult(CbbV3OddsBettingResultsByMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingResultsByMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResultCbbApi>(),
            CbbV3OddsBettingResultsByMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Splits - by Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketSplitCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingSplitsByBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each outcome type available in this market. This specific endpoint will return the movement from this market as well as the most recent.
    /// </remarks>
    public Task<BettingMarketSplitCbbApi> CbbV3OddsBettingSplitsByBettingMarket(CbbV3OddsBettingSplitsByBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingSplitsByMarketId/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketSplitCbbApi>(),
            CbbV3OddsBettingSplitsByBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Splits - by Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketSplitCbbApi"/> of <see cref="CbbV3OddsBettingSplitsByBettingMarketError"/> instance.</returns>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each outcome type available in this market. This specific endpoint will return the movement from this market as well as the most recent.
    /// </remarks>
    public Task<ApiResult<BettingMarketSplitCbbApi, CbbV3OddsBettingSplitsByBettingMarketError>> CbbV3OddsBettingSplitsByBettingMarketAsResult(CbbV3OddsBettingSplitsByBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingSplitsByMarketId/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketSplitCbbApi>(),
            CbbV3OddsBettingSplitsByBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Splits - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GameBettingSplitCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingSplitsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each market and their respective outcome types available in this game. This specific endpoint will return current splits for each available market and no line movement.
    /// </remarks>
    public Task<GameBettingSplitCbbApi> CbbV3OddsBettingSplitsByGame(CbbV3OddsBettingSplitsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/BettingSplitsByGameId/{gameId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameId", request.GameId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GameBettingSplitCbbApi>(),
            CbbV3OddsBettingSplitsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Splits - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GameBettingSplitCbbApi"/> of <see cref="CbbV3OddsBettingSplitsByGameError"/> instance.</returns>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each market and their respective outcome types available in this game. This specific endpoint will return current splits for each available market and no line movement.
    /// </remarks>
    public Task<ApiResult<GameBettingSplitCbbApi, CbbV3OddsBettingSplitsByGameError>> CbbV3OddsBettingSplitsByGameAsResult(CbbV3OddsBettingSplitsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/BettingSplitsByGameId/{gameId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameId", request.GameId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GameBettingSplitCbbApi>(),
            CbbV3OddsBettingSplitsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Trends - by Matchup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchupTrendsCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingTrendsByMatchupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns trends data for a given pairing of teams. Will return data even if the teams are not set to play this season. Intended for use on a specific game though it will work for other comparisons if applicable.
    /// </remarks>
    public Task<MatchupTrendsCbbApi> CbbV3OddsBettingTrendsByMatchup(CbbV3OddsBettingTrendsByMatchupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/MatchupTrends/{team}/{opponent}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("team", request.Team),
                new TemplateParam("opponent", request.Opponent),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchupTrendsCbbApi>(),
            CbbV3OddsBettingTrendsByMatchupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Trends - by Matchup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="MatchupTrendsCbbApi"/> of <see cref="CbbV3OddsBettingTrendsByMatchupError"/> instance.</returns>
    /// <remarks>
    /// Returns trends data for a given pairing of teams. Will return data even if the teams are not set to play this season. Intended for use on a specific game though it will work for other comparisons if applicable.
    /// </remarks>
    public Task<ApiResult<MatchupTrendsCbbApi, CbbV3OddsBettingTrendsByMatchupError>> CbbV3OddsBettingTrendsByMatchupAsResult(CbbV3OddsBettingTrendsByMatchupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/MatchupTrends/{team}/{opponent}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("team", request.Team),
                new TemplateParam("opponent", request.Opponent),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchupTrendsCbbApi>(),
            CbbV3OddsBettingTrendsByMatchupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Trends - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamTrendsCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsBettingTrendsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes recent team trends and performance against betting data in recent sets of games
    /// </remarks>
    public Task<TeamTrendsCbbApi> CbbV3OddsBettingTrendsByTeam(CbbV3OddsBettingTrendsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/TeamTrends/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTrendsCbbApi>(),
            CbbV3OddsBettingTrendsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Trends - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TeamTrendsCbbApi"/> of <see cref="CbbV3OddsBettingTrendsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Describes recent team trends and performance against betting data in recent sets of games
    /// </remarks>
    public Task<ApiResult<TeamTrendsCbbApi, CbbV3OddsBettingTrendsByTeamError>> CbbV3OddsBettingTrendsByTeamAsResult(CbbV3OddsBettingTrendsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/TeamTrends/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTrendsCbbApi>(),
            CbbV3OddsBettingTrendsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsInGameOddsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides in-play odds data for a given date. This means odds for games which are in-progress. Only serves the most recently seen data &amp; does not include line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsInGameOddsByDate(CbbV3OddsInGameOddsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/LiveGameOddsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsInGameOddsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsInGameOddsByDateError"/> instance.</returns>
    /// <remarks>
    /// Provides in-play odds data for a given date. This means odds for games which are in-progress. Only serves the most recently seen data &amp; does not include line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsInGameOddsByDateError>> CbbV3OddsInGameOddsByDateAsResult(CbbV3OddsInGameOddsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/LiveGameOddsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsInGameOddsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds - by Date [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsInGameOddsByDateSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsInGameOddsByDateSportsbookGroup(CbbV3OddsInGameOddsByDateSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/InGameOddsByDate/{date}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsInGameOddsByDateSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds - by Date [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsInGameOddsByDateSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsInGameOddsByDateSportsbookGroupError>> CbbV3OddsInGameOddsByDateSportsbookGroupAsResult(CbbV3OddsInGameOddsByDateSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/InGameOddsByDate/{date}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsInGameOddsByDateSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsInGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsInGameOddsLineMovement(CbbV3OddsInGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/LiveGameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsInGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsInGameOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsInGameOddsLineMovementError>> CbbV3OddsInGameOddsLineMovementAsResult(CbbV3OddsInGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/LiveGameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsInGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsInGameOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsInGameOddsLineMovementSportsbookGroup(CbbV3OddsInGameOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/InGameLineMovement/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsInGameOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsInGameOddsLineMovementSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsInGameOddsLineMovementSportsbookGroupError>> CbbV3OddsInGameOddsLineMovementSportsbookGroupAsResult(CbbV3OddsInGameOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/InGameLineMovement/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsInGameOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResultCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoResultCbbApi>> CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/InGameLineMovementWithResulting/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResultCbbApi>>(),
            CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResultCbbApi"/> of <see cref="CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoResultCbbApi>, CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/InGameLineMovementWithResulting/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResultCbbApi>>(),
            CbbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds - by Date [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game and non-full-game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/PreGameOddsByDate/{date}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds - by Date [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the full-game and non-full-game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError>> CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupAsResult(CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/PreGameOddsByDate/{date}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("date", request.Date),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the game odds ( for games on a given date. In this endpoint both full-game and partial-game odds are included. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/PreGameOddsLineMovement/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the game odds ( for games on a given date. In this endpoint both full-game and partial-game odds are included. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/PreGameOddsLineMovement/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResultCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the game odds ( for games on a given date. In this endpoint both full-game and partial-game odds are included. This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoResultCbbApi>> CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/PreGameOddsLineMovementWithResulting/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResultCbbApi>>(),
            CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResultCbbApi"/> of <see cref="CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the game odds ( for games on a given date. In this endpoint both full-game and partial-game odds are included. This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoResultCbbApi>, CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/PreGameOddsLineMovementWithResulting/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResultCbbApi>>(),
            CbbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsPreGameOddsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game core odds for games in a given date. This means moneyline, spread, and total. Only returns the most recently seen odds, not-including line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsPreGameOddsByDate(CbbV3OddsPreGameOddsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/GameOddsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsPreGameOddsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsPreGameOddsByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns the full-game core odds for games in a given date. This means moneyline, spread, and total. Only returns the most recently seen odds, not-including line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsPreGameOddsByDateError>> CbbV3OddsPreGameOddsByDateAsResult(CbbV3OddsPreGameOddsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/GameOddsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsPreGameOddsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsPreGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game core odds for a given GameID. This means moneyline, spread, and total. Only returns the most recently seen odds, not-including line movement. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoCbbApi>> CbbV3OddsPreGameOddsLineMovement(CbbV3OddsPreGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/GameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsPreGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoCbbApi"/> of <see cref="CbbV3OddsPreGameOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Returns the full-game core odds for a given GameID. This means moneyline, spread, and total. Only returns the most recently seen odds, not-including line movement. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoCbbApi>, CbbV3OddsPreGameOddsLineMovementError>> CbbV3OddsPreGameOddsLineMovementAsResult(CbbV3OddsPreGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/GameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoCbbApi>>(),
            CbbV3OddsPreGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SportsbookCbbApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CbbV3OddsSportsbooksByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<IReadOnlyList<SportsbookCbbApi>> CbbV3OddsSportsbooksByActive(CbbV3OddsSportsbooksByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/cbb/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SportsbookCbbApi>>(),
            CbbV3OddsSportsbooksByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SportsbookCbbApi"/> of <see cref="CbbV3OddsSportsbooksByActiveError"/> instance.</returns>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SportsbookCbbApi>, CbbV3OddsSportsbooksByActiveError>> CbbV3OddsSportsbooksByActiveAsResult(CbbV3OddsSportsbooksByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/cbb/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SportsbookCbbApi>>(),
            CbbV3OddsSportsbooksByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
