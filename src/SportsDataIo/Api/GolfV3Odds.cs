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
using SportsDataIo.Requests.GolfV3Odds;

namespace SportsDataIo.Api;

public sealed class GolfV3Odds
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GolfV3Odds(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingEventsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given date, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEventGolfApi>> GolfV3OddsBettingEventsByDate(GolfV3OddsBettingEventsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventGolfApi>>(),
            GolfV3OddsBettingEventsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventGolfApi"/> of <see cref="GolfV3OddsBettingEventsByDateError"/> instance.</returns>
    /// <remarks>
    /// The list of current BettingEvents for the given date, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventGolfApi>, GolfV3OddsBettingEventsByDateError>> GolfV3OddsBettingEventsByDateAsResult(GolfV3OddsBettingEventsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventGolfApi>>(),
            GolfV3OddsBettingEventsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingEventsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given season, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEventGolfApi>> GolfV3OddsBettingEventsBySeason(GolfV3OddsBettingEventsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventGolfApi>>(),
            GolfV3OddsBettingEventsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventGolfApi"/> of <see cref="GolfV3OddsBettingEventsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// The list of current BettingEvents for the given season, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventGolfApi>, GolfV3OddsBettingEventsBySeasonError>> GolfV3OddsBettingEventsBySeasonAsResult(GolfV3OddsBettingEventsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventGolfApi>>(),
            GolfV3OddsBettingEventsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Betting MarketReturns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<BettingMarketGolfApi> GolfV3OddsBettingMarket(GolfV3OddsBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketGolfApi>(),
            GolfV3OddsBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingMarketError"/> instance.</returns>
    /// <remarks>
    /// Betting MarketReturns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<ApiResult<BettingMarketGolfApi, GolfV3OddsBettingMarketError>> GolfV3OddsBettingMarketAsResult(GolfV3OddsBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketGolfApi>(),
            GolfV3OddsBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarketGolfApi> GolfV3OddsBettingMarketSportsbookGroup(GolfV3OddsBettingMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketGolfApi>(),
            GolfV3OddsBettingMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingMarketSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<BettingMarketGolfApi, GolfV3OddsBettingMarketSportsbookGroupError>> GolfV3OddsBettingMarketSportsbookGroupAsResult(GolfV3OddsBettingMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketGolfApi>(),
            GolfV3OddsBettingMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMarketsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketGolfApi>> GolfV3OddsBettingMarketsByEvent(GolfV3OddsBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingMarketsByEventError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByEventError>> GolfV3OddsBettingMarketsByEventAsResult(GolfV3OddsBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMarketsByEventSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketGolfApi>> GolfV3OddsBettingMarketsByEventSportsbookGroup(GolfV3OddsBettingMarketsByEventSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByEventSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingMarketsByEventSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByEventSportsbookGroupError>> GolfV3OddsBettingMarketsByEventSportsbookGroupAsResult(GolfV3OddsBettingMarketsByEventSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByEventSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMarketsByMarketTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketGolfApi>> GolfV3OddsBettingMarketsByMarketType(GolfV3OddsBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingMarketsByMarketTypeError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByMarketTypeError>> GolfV3OddsBettingMarketsByMarketTypeAsResult(GolfV3OddsBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketGolfApi>> GolfV3OddsBettingMarketsByMarketTypeSportsbookGroup(GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v3/golf/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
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
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/v3/golf/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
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
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMarketsByTournamentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props) and available outcomes for a given TournamentID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketGolfApi>> GolfV3OddsBettingMarketsByTournament(GolfV3OddsBettingMarketsByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingMarketsByTournamentID/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByTournamentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Tournament
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingMarketsByTournamentError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props) and available outcomes for a given TournamentID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByTournamentError>> GolfV3OddsBettingMarketsByTournamentAsResult(GolfV3OddsBettingMarketsByTournamentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingMarketsByTournamentID/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByTournamentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Tournament [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMarketsByTournamentSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props) and available outcomes for a given TournamentID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketGolfApi>> GolfV3OddsBettingMarketsByTournamentSportsbookGroup(GolfV3OddsBettingMarketsByTournamentSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingMarketsByTournamentID/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByTournamentSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Tournament [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingMarketsByTournamentSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props) and available outcomes for a given TournamentID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingMarketsByTournamentSportsbookGroupError>> GolfV3OddsBettingMarketsByTournamentSportsbookGroupAsResult(GolfV3OddsBettingMarketsByTournamentSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingMarketsByTournamentID/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingMarketsByTournamentSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingEntityMetadataCollectionGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<BettingEntityMetadataCollectionGolfApi> GolfV3OddsBettingMetadata(GolfV3OddsBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollectionGolfApi>(),
            GolfV3OddsBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingEntityMetadataCollectionGolfApi"/> of <see cref="GolfV3OddsBettingMetadataError"/> instance.</returns>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<ApiResult<BettingEntityMetadataCollectionGolfApi, GolfV3OddsBettingMetadataError>> GolfV3OddsBettingMetadataAsResult(GolfV3OddsBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollectionGolfApi>(),
            GolfV3OddsBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Tournament [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want other types of props it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketGolfApi>> GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroup(GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/BettingPlayerPropsByTournamentID/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Tournament [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketGolfApi"/> of <see cref="GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want other types of props it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketGolfApi>, GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError>> GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupAsResult(GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/BettingPlayerPropsByTournamentID/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketGolfApi>>(),
            GolfV3OddsBettingPlayerPropsByTournamentSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Play Tournament Odds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TournamentOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsInPlayTournamentOddsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// In-tournament odds, updating constantly throughout the tournament, without line movement.
    /// </remarks>
    public Task<TournamentOdds> GolfV3OddsInPlayTournamentOdds(GolfV3OddsInPlayTournamentOddsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/InPlayTournamentOdds/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsInPlayTournamentOddsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Play Tournament Odds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TournamentOdds"/> of <see cref="GolfV3OddsInPlayTournamentOddsError"/> instance.</returns>
    /// <remarks>
    /// In-tournament odds, updating constantly throughout the tournament, without line movement.
    /// </remarks>
    public Task<ApiResult<TournamentOdds, GolfV3OddsInPlayTournamentOddsError>> GolfV3OddsInPlayTournamentOddsAsResult(GolfV3OddsInPlayTournamentOddsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/InPlayTournamentOdds/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsInPlayTournamentOddsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Play Tournament Odds [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TournamentOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsInPlayTournamentOddsSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint. Called by Sportsbook Group.
    /// </remarks>
    public Task<TournamentOdds> GolfV3OddsInPlayTournamentOddsSportsbookGroup(GolfV3OddsInPlayTournamentOddsSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/InPlayTournamentOdds/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsInPlayTournamentOddsSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Play Tournament Odds [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TournamentOdds"/> of <see cref="GolfV3OddsInPlayTournamentOddsSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint. Called by Sportsbook Group.
    /// </remarks>
    public Task<ApiResult<TournamentOdds, GolfV3OddsInPlayTournamentOddsSportsbookGroupError>> GolfV3OddsInPlayTournamentOddsSportsbookGroupAsResult(GolfV3OddsInPlayTournamentOddsSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/InPlayTournamentOdds/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsInPlayTournamentOddsSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Play Tournament Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TournamentOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsInPlayTournamentOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// In-tournament odds, updating constantly throughout the tournament, with line movement. As this is for historical line movement, the cache time is set slower than the normal In-Play Tournament Odds endpoint.
    /// </remarks>
    public Task<TournamentOdds> GolfV3OddsInPlayTournamentOddsLineMovement(GolfV3OddsInPlayTournamentOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/InPlayTournamentOddsLineMovement/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsInPlayTournamentOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Play Tournament Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TournamentOdds"/> of <see cref="GolfV3OddsInPlayTournamentOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// In-tournament odds, updating constantly throughout the tournament, with line movement. As this is for historical line movement, the cache time is set slower than the normal In-Play Tournament Odds endpoint.
    /// </remarks>
    public Task<ApiResult<TournamentOdds, GolfV3OddsInPlayTournamentOddsLineMovementError>> GolfV3OddsInPlayTournamentOddsLineMovementAsResult(GolfV3OddsInPlayTournamentOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/InPlayTournamentOddsLineMovement/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsInPlayTournamentOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Play Tournament Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TournamentOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint. Called by Sportsbook Group.
    /// </remarks>
    public Task<TournamentOdds> GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroup(GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/InPlayTournamentOddsLineMovement/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Play Tournament Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TournamentOdds"/> of <see cref="GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint. Called by Sportsbook Group.
    /// </remarks>
    public Task<ApiResult<TournamentOdds, GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError>> GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupAsResult(GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/InPlayTournamentOddsLineMovement/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsInPlayTournamentOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SportsbookGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsSportsbooksByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<IReadOnlyList<SportsbookGolfApi>> GolfV3OddsSportsbooksByActive(GolfV3OddsSportsbooksByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SportsbookGolfApi>>(),
            GolfV3OddsSportsbooksByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SportsbookGolfApi"/> of <see cref="GolfV3OddsSportsbooksByActiveError"/> instance.</returns>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SportsbookGolfApi>, GolfV3OddsSportsbooksByActiveError>> GolfV3OddsSportsbooksByActiveAsResult(GolfV3OddsSportsbooksByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SportsbookGolfApi>>(),
            GolfV3OddsSportsbooksByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tournament Odds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TournamentOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsTournamentOddsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, without line movement.
    /// </remarks>
    public Task<TournamentOdds> GolfV3OddsTournamentOdds(GolfV3OddsTournamentOddsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/TournamentOdds/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsTournamentOddsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tournament Odds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TournamentOdds"/> of <see cref="GolfV3OddsTournamentOddsError"/> instance.</returns>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, without line movement.
    /// </remarks>
    public Task<ApiResult<TournamentOdds, GolfV3OddsTournamentOddsError>> GolfV3OddsTournamentOddsAsResult(GolfV3OddsTournamentOddsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/TournamentOdds/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsTournamentOddsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tournament Odds [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TournamentOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsTournamentOddsSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint. Called by Sportsbook Group.
    /// </remarks>
    public Task<TournamentOdds> GolfV3OddsTournamentOddsSportsbookGroup(GolfV3OddsTournamentOddsSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/TournamentOdds/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsTournamentOddsSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tournament Odds [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TournamentOdds"/> of <see cref="GolfV3OddsTournamentOddsSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint. Called by Sportsbook Group.
    /// </remarks>
    public Task<ApiResult<TournamentOdds, GolfV3OddsTournamentOddsSportsbookGroupError>> GolfV3OddsTournamentOddsSportsbookGroupAsResult(GolfV3OddsTournamentOddsSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/TournamentOdds/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsTournamentOddsSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tournament Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TournamentOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsTournamentOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint.
    /// </remarks>
    public Task<TournamentOdds> GolfV3OddsTournamentOddsLineMovement(GolfV3OddsTournamentOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/TournamentOddsLineMovement/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsTournamentOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tournament Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TournamentOdds"/> of <see cref="GolfV3OddsTournamentOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint.
    /// </remarks>
    public Task<ApiResult<TournamentOdds, GolfV3OddsTournamentOddsLineMovementError>> GolfV3OddsTournamentOddsLineMovementAsResult(GolfV3OddsTournamentOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/TournamentOddsLineMovement/{tournamentid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("tournamentid", request.Tournamentid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsTournamentOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tournament Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TournamentOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3OddsTournamentOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint. Called by Sportsbook Group.
    /// </remarks>
    public Task<TournamentOdds> GolfV3OddsTournamentOddsLineMovementSportsbookGroup(GolfV3OddsTournamentOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/odds/{format}/TournamentOddsLineMovement/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsTournamentOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Tournament Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TournamentOdds"/> of <see cref="GolfV3OddsTournamentOddsLineMovementSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Pre-tournament odds, updating constantly until the tournament begins, with line movement. As this is for historical line movement, the cache time is set slower than the normal Tournament Odds endpoint. Called by Sportsbook Group.
    /// </remarks>
    public Task<ApiResult<TournamentOdds, GolfV3OddsTournamentOddsLineMovementSportsbookGroupError>> GolfV3OddsTournamentOddsLineMovementSportsbookGroupAsResult(GolfV3OddsTournamentOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/odds/{format}/TournamentOddsLineMovement/{tournamentid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("tournamentid", request.Tournamentid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TournamentOdds>(),
            GolfV3OddsTournamentOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
