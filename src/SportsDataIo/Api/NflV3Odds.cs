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
using SportsDataIo.Requests.NflV3Odds;

namespace SportsDataIo.Api;

public sealed class NflV3Odds
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NflV3Odds(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingEventsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given date, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent>> NflV3OddsBettingEventsByDate(NflV3OddsBettingEventsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent>>(),
            NflV3OddsBettingEventsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent"/> of <see cref="NflV3OddsBettingEventsByDateError"/> instance.</returns>
    /// <remarks>
    /// The list of current BettingEvents for the given date, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEvent>, NflV3OddsBettingEventsByDateError>> NflV3OddsBettingEventsByDateAsResult(NflV3OddsBettingEventsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent>>(),
            NflV3OddsBettingEventsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingEventsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given season, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent>> NflV3OddsBettingEventsBySeason(NflV3OddsBettingEventsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent>>(),
            NflV3OddsBettingEventsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent"/> of <see cref="NflV3OddsBettingEventsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// The list of current BettingEvents for the given season, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEvent>, NflV3OddsBettingEventsBySeasonError>> NflV3OddsBettingEventsBySeasonAsResult(NflV3OddsBettingEventsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent>>(),
            NflV3OddsBettingEventsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingFuturesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement.
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent>> NflV3OddsBettingFuturesBySeason(NflV3OddsBettingFuturesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingFuturesBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent>>(),
            NflV3OddsBettingFuturesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent"/> of <see cref="NflV3OddsBettingFuturesBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEvent>, NflV3OddsBettingFuturesBySeasonError>> NflV3OddsBettingFuturesBySeasonAsResult(NflV3OddsBettingFuturesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingFuturesBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent>>(),
            NflV3OddsBettingFuturesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingFuturesBySeasonSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent>> NflV3OddsBettingFuturesBySeasonSportsbookGroup(NflV3OddsBettingFuturesBySeasonSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingFuturesBySeason/{season}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent>>(),
            NflV3OddsBettingFuturesBySeasonSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent"/> of <see cref="NflV3OddsBettingFuturesBySeasonSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEvent>, NflV3OddsBettingFuturesBySeasonSportsbookGroupError>> NflV3OddsBettingFuturesBySeasonSportsbookGroupAsResult(NflV3OddsBettingFuturesBySeasonSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingFuturesBySeason/{season}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent>>(),
            NflV3OddsBettingFuturesBySeasonSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<BettingMarket> NflV3OddsBettingMarket(NflV3OddsBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket>(),
            NflV3OddsBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingMarketError"/> instance.</returns>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<ApiResult<BettingMarket, NflV3OddsBettingMarketError>> NflV3OddsBettingMarketAsResult(NflV3OddsBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket>(),
            NflV3OddsBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.&lt;br&gt;&lt;br&gt;A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarket> NflV3OddsBettingMarketSportsbookGroup(NflV3OddsBettingMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket>(),
            NflV3OddsBettingMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingMarketSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.&lt;br&gt;&lt;br&gt;A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<BettingMarket, NflV3OddsBettingMarketSportsbookGroupError>> NflV3OddsBettingMarketSportsbookGroupAsResult(NflV3OddsBettingMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket>(),
            NflV3OddsBettingMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMarketsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NflV3OddsBettingMarketsByEvent(NflV3OddsBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingMarketsByEventError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByEventError>> NflV3OddsBettingMarketsByEventAsResult(NflV3OddsBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMarketsByEventSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NflV3OddsBettingMarketsByEventSportsbookGroup(NflV3OddsBettingMarketsByEventSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByEventSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingMarketsByEventSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByEventSportsbookGroupError>> NflV3OddsBettingMarketsByEventSportsbookGroupAsResult(NflV3OddsBettingMarketsByEventSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByEventSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMarketsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NflV3OddsBettingMarketsByGame(NflV3OddsBettingMarketsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketsByScoreID/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingMarketsByGameError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByGameError>> NflV3OddsBettingMarketsByGameAsResult(NflV3OddsBettingMarketsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketsByScoreID/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMarketsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NflV3OddsBettingMarketsByGameSportsbookGroup(NflV3OddsBettingMarketsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketsByGameID/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingMarketsByGameSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByGameSportsbookGroupError>> NflV3OddsBettingMarketsByGameSportsbookGroupAsResult(NflV3OddsBettingMarketsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketsByGameID/{gameid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameid", request.Gameid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMarketsByMarketTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NflV3OddsBettingMarketsByMarketType(NflV3OddsBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingMarketsByMarketTypeError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByMarketTypeError>> NflV3OddsBettingMarketsByMarketTypeAsResult(NflV3OddsBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NflV3OddsBettingMarketsByMarketTypeSportsbookGroup(NflV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v3/nfl/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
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
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError>> NflV3OddsBettingMarketsByMarketTypeSportsbookGroupAsResult(NflV3OddsBettingMarketsByMarketTypeSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/v3/nfl/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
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
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingMarketsByMarketTypeSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingEntityMetadataCollection"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<BettingEntityMetadataCollection> NflV3OddsBettingMetadata(NflV3OddsBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollection>(),
            NflV3OddsBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingEntityMetadataCollection"/> of <see cref="NflV3OddsBettingMetadataError"/> instance.</returns>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<ApiResult<BettingEntityMetadataCollection, NflV3OddsBettingMetadataError>> NflV3OddsBettingMetadataAsResult(NflV3OddsBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollection>(),
            NflV3OddsBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingPlayerPropsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NflV3OddsBettingPlayerPropsByGame(NflV3OddsBettingPlayerPropsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingPlayerPropsByScoreID/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingPlayerPropsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingPlayerPropsByGameError"/> instance.</returns>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingPlayerPropsByGameError>> NflV3OddsBettingPlayerPropsByGameAsResult(NflV3OddsBettingPlayerPropsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingPlayerPropsByScoreID/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingPlayerPropsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingPlayerPropsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NflV3OddsBettingPlayerPropsByGameSportsbookGroup(NflV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingPlayerPropsByScoreID/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingPlayerPropsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> of <see cref="NflV3OddsBettingPlayerPropsByGameSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarket>, NflV3OddsBettingPlayerPropsByGameSportsbookGroupError>> NflV3OddsBettingPlayerPropsByGameSportsbookGroupAsResult(NflV3OddsBettingPlayerPropsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingPlayerPropsByScoreID/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NflV3OddsBettingPlayerPropsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Results - by Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingResultsByMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost.
    /// </remarks>
    public Task<BettingMarketResult> NflV3OddsBettingResultsByMarket(NflV3OddsBettingResultsByMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketResults/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResult>(),
            NflV3OddsBettingResultsByMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Results - by Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketResult"/> of <see cref="NflV3OddsBettingResultsByMarketError"/> instance.</returns>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost.
    /// </remarks>
    public Task<ApiResult<BettingMarketResult, NflV3OddsBettingResultsByMarketError>> NflV3OddsBettingResultsByMarketAsResult(NflV3OddsBettingResultsByMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingMarketResults/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResult>(),
            NflV3OddsBettingResultsByMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Results - by Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingResultsByMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarketResult> NflV3OddsBettingResultsByMarketSportsbookGroup(NflV3OddsBettingResultsByMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingResultsByMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResult>(),
            NflV3OddsBettingResultsByMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Results - by Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketResult"/> of <see cref="NflV3OddsBettingResultsByMarketSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<BettingMarketResult, NflV3OddsBettingResultsByMarketSportsbookGroupError>> NflV3OddsBettingResultsByMarketSportsbookGroupAsResult(NflV3OddsBettingResultsByMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingResultsByMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResult>(),
            NflV3OddsBettingResultsByMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Splits - by Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketSplit"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingSplitsByBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each outcome type available in this market. This specific endpoint will return the movement from this market as well as the most recent.
    /// </remarks>
    public Task<BettingMarketSplit> NflV3OddsBettingSplitsByBettingMarket(NflV3OddsBettingSplitsByBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingSplitsByMarketId/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketSplit>(),
            NflV3OddsBettingSplitsByBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Splits - by Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketSplit"/> of <see cref="NflV3OddsBettingSplitsByBettingMarketError"/> instance.</returns>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each outcome type available in this market. This specific endpoint will return the movement from this market as well as the most recent.
    /// </remarks>
    public Task<ApiResult<BettingMarketSplit, NflV3OddsBettingSplitsByBettingMarketError>> NflV3OddsBettingSplitsByBettingMarketAsResult(NflV3OddsBettingSplitsByBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingSplitsByMarketId/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketSplit>(),
            NflV3OddsBettingSplitsByBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Splits - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GameBettingSplit"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingSplitsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each market and their respective outcome types available in this game. This specific endpoint will return current splits for each available market and no line movement.
    /// </remarks>
    public Task<GameBettingSplit> NflV3OddsBettingSplitsByGame(NflV3OddsBettingSplitsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/BettingSplitsByScoreId/{scoreId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreId", request.ScoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GameBettingSplit>(),
            NflV3OddsBettingSplitsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Splits - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GameBettingSplit"/> of <see cref="NflV3OddsBettingSplitsByGameError"/> instance.</returns>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each market and their respective outcome types available in this game. This specific endpoint will return current splits for each available market and no line movement.
    /// </remarks>
    public Task<ApiResult<GameBettingSplit, NflV3OddsBettingSplitsByGameError>> NflV3OddsBettingSplitsByGameAsResult(NflV3OddsBettingSplitsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/BettingSplitsByScoreId/{scoreId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreId", request.ScoreId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GameBettingSplit>(),
            NflV3OddsBettingSplitsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Trends - by Matchup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchupTrends"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingTrendsByMatchupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns trends data for a given pairing of teams. Will return data even if the teams are not set to play this season. Intended for use on a specific game, though it will work for other comparisons if applicable.
    /// </remarks>
    public Task<MatchupTrends> NflV3OddsBettingTrendsByMatchup(NflV3OddsBettingTrendsByMatchupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/MatchupTrends/{team}/{opponent}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("team", request.Team),
                new TemplateParam("opponent", request.Opponent),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchupTrends>(),
            NflV3OddsBettingTrendsByMatchupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Trends - by Matchup
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="MatchupTrends"/> of <see cref="NflV3OddsBettingTrendsByMatchupError"/> instance.</returns>
    /// <remarks>
    /// Returns trends data for a given pairing of teams. Will return data even if the teams are not set to play this season. Intended for use on a specific game, though it will work for other comparisons if applicable.
    /// </remarks>
    public Task<ApiResult<MatchupTrends, NflV3OddsBettingTrendsByMatchupError>> NflV3OddsBettingTrendsByMatchupAsResult(NflV3OddsBettingTrendsByMatchupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/MatchupTrends/{team}/{opponent}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("team", request.Team),
                new TemplateParam("opponent", request.Opponent),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchupTrends>(),
            NflV3OddsBettingTrendsByMatchupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Trends - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamTrends"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsBettingTrendsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes recent team trends and performance against betting data in recent sets of games.
    /// </remarks>
    public Task<TeamTrends> NflV3OddsBettingTrendsByTeam(NflV3OddsBettingTrendsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/TeamTrends/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTrends>(),
            NflV3OddsBettingTrendsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Trends - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="TeamTrends"/> of <see cref="NflV3OddsBettingTrendsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Describes recent team trends and performance against betting data in recent sets of games.
    /// </remarks>
    public Task<ApiResult<TeamTrends, NflV3OddsBettingTrendsByTeamError>> NflV3OddsBettingTrendsByTeamAsResult(NflV3OddsBettingTrendsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/TeamTrends/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTrends>(),
            NflV3OddsBettingTrendsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsInGameOddsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsInGameOddsByWeek(NflV3OddsInGameOddsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/LiveGameOddsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsInGameOddsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsInGameOddsByWeekError"/> instance.</returns>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsInGameOddsByWeekError>> NflV3OddsInGameOddsByWeekAsResult(NflV3OddsInGameOddsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/LiveGameOddsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsInGameOddsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds by Week [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsInGameOddsByWeekSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsInGameOddsByWeekSportsbookGroup(NflV3OddsInGameOddsByWeekSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/InGameOddsByWeek/{season}/{week}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsInGameOddsByWeekSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds by Week [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsInGameOddsByWeekSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsInGameOddsByWeekSportsbookGroupError>> NflV3OddsInGameOddsByWeekSportsbookGroupAsResult(NflV3OddsInGameOddsByWeekSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/InGameOddsByWeek/{season}/{week}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsInGameOddsByWeekSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsInGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsInGameOddsLineMovement(NflV3OddsInGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/LiveGameOddsLineMovement/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsInGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsInGameOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsInGameOddsLineMovementError>> NflV3OddsInGameOddsLineMovementAsResult(NflV3OddsInGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/LiveGameOddsLineMovement/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsInGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsInGameOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsInGameOddsLineMovementSportsbookGroup(NflV3OddsInGameOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/InGameLineMovement/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsInGameOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsInGameOddsLineMovementSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsInGameOddsLineMovementSportsbookGroupError>> NflV3OddsInGameOddsLineMovementSportsbookGroupAsResult(NflV3OddsInGameOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/InGameLineMovement/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsInGameOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provides in-play odds line movement data for a given game. This means odds for games which are in-progress. Serves full line movement and is intended for showing the trend over a game rather than the most up-to-the second lines.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoResult>> NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/InGameLineMovementWithResulting/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResult>>(),
            NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// In-Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResult"/> of <see cref="NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Provides in-play odds line movement data for a given game. This means odds for games which are in-progress. Serves full line movement and is intended for showing the trend over a game rather than the most up-to-the second lines.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoResult>, NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError>> NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupAsResult(NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/InGameLineMovementWithResulting/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResult>>(),
            NflV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Period Game Odds - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsPeriodGameOddsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games in a given week and season. Non-full-game means 1st-half or 1st-quarter, for example, rather than full game. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsPeriodGameOddsByWeek(NflV3OddsPeriodGameOddsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/AlternateMarketGameOddsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPeriodGameOddsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Period Game Odds - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsPeriodGameOddsByWeekError"/> instance.</returns>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games in a given week and season. Non-full-game means 1st-half or 1st-quarter, for example, rather than full game. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPeriodGameOddsByWeekError>> NflV3OddsPeriodGameOddsByWeekAsResult(NflV3OddsPeriodGameOddsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/AlternateMarketGameOddsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPeriodGameOddsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Period Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsPeriodGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games in a given week and season. Non-full-game means 1st-half or 1st-quarter, for example, rather than full game. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsPeriodGameOddsLineMovement(NflV3OddsPeriodGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/AlternateMarketGameOddsLineMovement/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPeriodGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Period Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsPeriodGameOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games in a given week and season. Non-full-game means 1st-half or 1st-quarter, for example, rather than full game. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPeriodGameOddsLineMovementError>> NflV3OddsPeriodGameOddsLineMovementAsResult(NflV3OddsPeriodGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/AlternateMarketGameOddsLineMovement/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPeriodGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds - by Week [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game and non-full-game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup(NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/PreGameOddsByWeek/{season}/{week}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds - by Week [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the full-game and non-full-game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError>> NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupAsResult(NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/PreGameOddsByWeek/{season}/{week}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the game odds (for games in a given week and season. In this endpoint both full-game and partial-game odds are included. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/PreGameOddsLineMovement/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the game odds (for games in a given week and season. In this endpoint both full-game and partial-game odds are included. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError>> NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupAsResult(NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/PreGameOddsLineMovement/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResult"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the game odds ( for games in a given week and season. In this endpoint both full-game and partial-game odds are included.&lt;br&gt;&lt;br&gt;This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost.&lt;br&gt;&lt;br&gt;Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.&lt;br&gt;&lt;br&gt;A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoResult>> NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/PreGameOddsLineMovementWithResulting/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResult>>(),
            NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResult"/> of <see cref="NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the game odds ( for games in a given week and season. In this endpoint both full-game and partial-game odds are included.&lt;br&gt;&lt;br&gt;This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost.&lt;br&gt;&lt;br&gt;Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.&lt;br&gt;&lt;br&gt;A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoResult>, NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError>> NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupAsResult(NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/PreGameOddsLineMovementWithResulting/{scoreid}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("scoreid", request.Scoreid),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResult>>(),
            NflV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsPreGameOddsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game core odds for games in a given week &amp; season. This means moneyline, spread, and total. Only returns the most recently seen odds, not-including line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsPreGameOddsByWeek(NflV3OddsPreGameOddsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/GameOddsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPreGameOddsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsPreGameOddsByWeekError"/> instance.</returns>
    /// <remarks>
    /// Returns the full-game core odds for games in a given week &amp; season. This means moneyline, spread, and total. Only returns the most recently seen odds, not-including line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPreGameOddsByWeekError>> NflV3OddsPreGameOddsByWeekAsResult(NflV3OddsPreGameOddsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/GameOddsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPreGameOddsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsPreGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game core odds for a given ScoreID. This means moneyline, spread, and total. Only returns the most recently seen odds, not-including line movement. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo>> NflV3OddsPreGameOddsLineMovement(NflV3OddsPreGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/GameOddsLineMovement/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPreGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo"/> of <see cref="NflV3OddsPreGameOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Returns the full-game core odds for a given ScoreID. This means moneyline, spread, and total. Only returns the most recently seen odds, not-including line movement. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfo>, NflV3OddsPreGameOddsLineMovementError>> NflV3OddsPreGameOddsLineMovementAsResult(NflV3OddsPreGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/GameOddsLineMovement/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo>>(),
            NflV3OddsPreGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Sportsbook"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3OddsSportsbooksActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a list for mapping SportsbookID to the Sportsbook name.
    /// </remarks>
    public Task<IReadOnlyList<Sportsbook>> NflV3OddsSportsbooksActive(NflV3OddsSportsbooksActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Sportsbook>>(),
            NflV3OddsSportsbooksActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Sportsbook"/> of <see cref="NflV3OddsSportsbooksActiveError"/> instance.</returns>
    /// <remarks>
    /// Returns a list for mapping SportsbookID to the Sportsbook name.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Sportsbook>, NflV3OddsSportsbooksActiveError>> NflV3OddsSportsbooksActiveAsResult(NflV3OddsSportsbooksActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Sportsbook>>(),
            NflV3OddsSportsbooksActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
