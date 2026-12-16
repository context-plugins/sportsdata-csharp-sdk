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
using SportsDataIo.Requests.WnbaV3Scores;

namespace SportsDataIo.Api;

public sealed class WnbaV3Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal WnbaV3Scores(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Are Games In Progress
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="bool"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresAreGamesInProgressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Are Games In Progress
    /// </remarks>
    public Task<bool> WnbaV3ScoresAreGamesInProgress(WnbaV3ScoresAreGamesInProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            WnbaV3ScoresAreGamesInProgressError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Are Games In Progress
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="bool"/> of <see cref="WnbaV3ScoresAreGamesInProgressError"/> instance.</returns>
    /// <remarks>
    /// Are Games In Progress
    /// </remarks>
    public Task<ApiResult<bool, WnbaV3ScoresAreGamesInProgressError>> WnbaV3ScoresAreGamesInProgressAsResult(WnbaV3ScoresAreGamesInProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            WnbaV3ScoresAreGamesInProgressError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingEventsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given date. Events in this include market information but no outcomes will be included here. Intended to allow both visibility to Events in order to match up Events -&gt; Games via the included GameID (where applicable) as well as provide a list of MarketIDs which are included in the given event.
    /// </remarks>
    public Task<IReadOnlyList<BettingEventWnbaApi>> WnbaV3ScoresBettingEventsByDate(WnbaV3ScoresBettingEventsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventWnbaApi>>(),
            WnbaV3ScoresBettingEventsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventWnbaApi"/> of <see cref="WnbaV3ScoresBettingEventsByDateError"/> instance.</returns>
    /// <remarks>
    /// The list of current BettingEvents for the given date. Events in this include market information but no outcomes will be included here. Intended to allow both visibility to Events in order to match up Events -&gt; Games via the included GameID (where applicable) as well as provide a list of MarketIDs which are included in the given event.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventWnbaApi>, WnbaV3ScoresBettingEventsByDateError>> WnbaV3ScoresBettingEventsByDateAsResult(WnbaV3ScoresBettingEventsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventWnbaApi>>(),
            WnbaV3ScoresBettingEventsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingEventsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full list of BetttingEvents for the given season. Intended for those who need to tie BettingEventIDs to GameIDs.
    /// </remarks>
    public Task<IReadOnlyList<BettingEventWnbaApi>> WnbaV3ScoresBettingEventsBySeason(WnbaV3ScoresBettingEventsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventWnbaApi>>(),
            WnbaV3ScoresBettingEventsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventWnbaApi"/> of <see cref="WnbaV3ScoresBettingEventsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Returns the full list of BetttingEvents for the given season. Intended for those who need to tie BettingEventIDs to GameIDs.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventWnbaApi>, WnbaV3ScoresBettingEventsBySeasonError>> WnbaV3ScoresBettingEventsBySeasonAsResult(WnbaV3ScoresBettingEventsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventWnbaApi>>(),
            WnbaV3ScoresBettingEventsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingFuturesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures outcomes for the given season. Does not include line movement.
    /// </remarks>
    public Task<IReadOnlyList<BettingEventWnbaApi>> WnbaV3ScoresBettingFuturesBySeason(WnbaV3ScoresBettingFuturesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingFuturesBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventWnbaApi>>(),
            WnbaV3ScoresBettingFuturesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventWnbaApi"/> of <see cref="WnbaV3ScoresBettingFuturesBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Returns available Futures outcomes for the given season. Does not include line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventWnbaApi>, WnbaV3ScoresBettingFuturesBySeasonError>> WnbaV3ScoresBettingFuturesBySeasonAsResult(WnbaV3ScoresBettingFuturesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingFuturesBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventWnbaApi>>(),
            WnbaV3ScoresBettingFuturesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingEventWnbaApi>> WnbaV3ScoresBettingFuturesBySeasonSportsbookGroup(WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingFuturesBySeason/{season}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventWnbaApi>>(),
            WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Futures - by Season [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventWnbaApi"/> of <see cref="WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventWnbaApi>, WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError>> WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupAsResult(WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingFuturesBySeason/{season}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventWnbaApi>>(),
            WnbaV3ScoresBettingFuturesBySeasonSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<BettingMarketWnbaApi> WnbaV3ScoresBettingMarket(WnbaV3ScoresBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketWnbaApi>(),
            WnbaV3ScoresBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingMarketError"/> instance.</returns>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<ApiResult<BettingMarketWnbaApi, WnbaV3ScoresBettingMarketError>> WnbaV3ScoresBettingMarketAsResult(WnbaV3ScoresBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketWnbaApi>(),
            WnbaV3ScoresBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarketWnbaApi> WnbaV3ScoresBettingMarketSportsbookGroup(WnbaV3ScoresBettingMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketWnbaApi>(),
            WnbaV3ScoresBettingMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingMarketSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<BettingMarketWnbaApi, WnbaV3ScoresBettingMarketSportsbookGroupError>> WnbaV3ScoresBettingMarketSportsbookGroupAsResult(WnbaV3ScoresBettingMarketSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("marketId", request.MarketId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketWnbaApi>(),
            WnbaV3ScoresBettingMarketSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMarketsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketWnbaApi>> WnbaV3ScoresBettingMarketsByEvent(WnbaV3ScoresBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingMarketsByEventError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByEventError>> WnbaV3ScoresBettingMarketsByEventAsResult(WnbaV3ScoresBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMarketsByEventSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketWnbaApi>> WnbaV3ScoresBettingMarketsByEventSportsbookGroup(WnbaV3ScoresBettingMarketsByEventSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByEventSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingMarketsByEventSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByEventSportsbookGroupError>> WnbaV3ScoresBettingMarketsByEventSportsbookGroupAsResult(WnbaV3ScoresBettingMarketsByEventSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByEventSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMarketsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketWnbaApi>> WnbaV3ScoresBettingMarketsByGame(WnbaV3ScoresBettingMarketsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingMarketsByGameID/{gameID}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameID", request.GameId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingMarketsByGameError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByGameError>> WnbaV3ScoresBettingMarketsByGameAsResult(WnbaV3ScoresBettingMarketsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingMarketsByGameID/{gameID}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameID", request.GameId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMarketsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketWnbaApi>> WnbaV3ScoresBettingMarketsByGameSportsbookGroup(WnbaV3ScoresBettingMarketsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingMarketsByGameID/{gameID}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameID", request.GameId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingMarketsByGameSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByGameSportsbookGroupError>> WnbaV3ScoresBettingMarketsByGameSportsbookGroupAsResult(WnbaV3ScoresBettingMarketsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingMarketsByGameID/{gameID}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameID", request.GameId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMarketsByMarketTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketWnbaApi>> WnbaV3ScoresBettingMarketsByMarketType(WnbaV3ScoresBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingMarketsByMarketTypeError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByMarketTypeError>> WnbaV3ScoresBettingMarketsByMarketTypeAsResult(WnbaV3ScoresBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketWnbaApi>> WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroup(WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default(
                "/v3/wnba/scores/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError>> WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupAsResult(WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default(
                "/v3/wnba/scores/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeID", request.MarketTypeId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingMarketsByMarketTypeSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingEntityMetadataCollectionWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names.
    /// </remarks>
    public Task<BettingEntityMetadataCollectionWnbaApi> WnbaV3ScoresBettingMetadata(WnbaV3ScoresBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollectionWnbaApi>(),
            WnbaV3ScoresBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingEntityMetadataCollectionWnbaApi"/> of <see cref="WnbaV3ScoresBettingMetadataError"/> instance.</returns>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names.
    /// </remarks>
    public Task<ApiResult<BettingEntityMetadataCollectionWnbaApi, WnbaV3ScoresBettingMetadataError>> WnbaV3ScoresBettingMetadataAsResult(WnbaV3ScoresBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollectionWnbaApi>(),
            WnbaV3ScoresBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingPlayerPropsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketWnbaApi>> WnbaV3ScoresBettingPlayerPropsByGame(WnbaV3ScoresBettingPlayerPropsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingPlayerPropsByGameID/{gameId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameId", request.GameId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingPlayerPropsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingPlayerPropsByGameError"/> instance.</returns>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingPlayerPropsByGameError>> WnbaV3ScoresBettingPlayerPropsByGameAsResult(WnbaV3ScoresBettingPlayerPropsByGameRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingPlayerPropsByGameID/{gameId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameId", request.GameId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingPlayerPropsByGameError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketWnbaApi>> WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroup(WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BettingPlayerPropsByGameID/{gameId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameId", request.GameId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Player Props - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketWnbaApi"/> of <see cref="WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError"/> instance.</returns>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketWnbaApi>, WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError>> WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupAsResult(WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BettingPlayerPropsByGameID/{gameId}/{sportsbookgroup}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("gameId", request.GameId),
                new TemplateParam("sportsbookgroup", request.Sportsbookgroup),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketWnbaApi>>(),
            WnbaV3ScoresBettingPlayerPropsByGameSportsbookGroupError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScoreWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBoxScoreFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<BoxScoreWnbaApi> WnbaV3ScoresBoxScoreFinal(WnbaV3ScoresBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BoxScoreFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreWnbaApi>(),
            WnbaV3ScoresBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScoreWnbaApi"/> of <see cref="WnbaV3ScoresBoxScoreFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<BoxScoreWnbaApi, WnbaV3ScoresBoxScoreFinalError>> WnbaV3ScoresBoxScoreFinalAsResult(WnbaV3ScoresBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BoxScoreFinal/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreWnbaApi>(),
            WnbaV3ScoresBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScoreWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBoxScoreLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<BoxScoreWnbaApi> WnbaV3ScoresBoxScoreLiveFinal(WnbaV3ScoresBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BoxScore/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreWnbaApi>(),
            WnbaV3ScoresBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScoreWnbaApi"/> of <see cref="WnbaV3ScoresBoxScoreLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<ApiResult<BoxScoreWnbaApi, WnbaV3ScoresBoxScoreLiveFinalError>> WnbaV3ScoresBoxScoreLiveFinalAsResult(WnbaV3ScoresBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BoxScore/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreWnbaApi>(),
            WnbaV3ScoresBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBoxScoresByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreWnbaApi>> WnbaV3ScoresBoxScoresByDateFinal(WnbaV3ScoresBoxScoresByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BoxScoresFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreWnbaApi>>(),
            WnbaV3ScoresBoxScoresByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreWnbaApi"/> of <see cref="WnbaV3ScoresBoxScoresByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreWnbaApi>, WnbaV3ScoresBoxScoresByDateFinalError>> WnbaV3ScoresBoxScoresByDateFinalAsResult(WnbaV3ScoresBoxScoresByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BoxScoresFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreWnbaApi>>(),
            WnbaV3ScoresBoxScoresByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresBoxScoresByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreWnbaApi>> WnbaV3ScoresBoxScoresByDateLiveFinal(WnbaV3ScoresBoxScoresByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/BoxScores/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreWnbaApi>>(),
            WnbaV3ScoresBoxScoresByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreWnbaApi"/> of <see cref="WnbaV3ScoresBoxScoresByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreWnbaApi>, WnbaV3ScoresBoxScoresByDateLiveFinalError>> WnbaV3ScoresBoxScoresByDateLiveFinalAsResult(WnbaV3ScoresBoxScoresByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/BoxScores/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreWnbaApi>>(),
            WnbaV3ScoresBoxScoresByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresGamesByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, as well as all of the quarter scores and full-time score, delivered as the game ends.
    /// </remarks>
    public Task<IReadOnlyList<GameWnbaApi>> WnbaV3ScoresGamesByDateFinal(WnbaV3ScoresGamesByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameWnbaApi>>(),
            WnbaV3ScoresGamesByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameWnbaApi"/> of <see cref="WnbaV3ScoresGamesByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Full scores and gameday info, as well as all of the quarter scores and full-time score, delivered as the game ends.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameWnbaApi>, WnbaV3ScoresGamesByDateFinalError>> WnbaV3ScoresGamesByDateFinalAsResult(WnbaV3ScoresGamesByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/GamesByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameWnbaApi>>(),
            WnbaV3ScoresGamesByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresGamesByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes half and score info. Gameday info includes TV channel etc
    /// </remarks>
    public Task<IReadOnlyList<GameWnbaApi>> WnbaV3ScoresGamesByDateLiveFinal(WnbaV3ScoresGamesByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameWnbaApi>>(),
            WnbaV3ScoresGamesByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameWnbaApi"/> of <see cref="WnbaV3ScoresGamesByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes half and score info. Gameday info includes TV channel etc
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameWnbaApi>, WnbaV3ScoresGamesByDateLiveFinalError>> WnbaV3ScoresGamesByDateLiveFinalAsResult(WnbaV3ScoresGamesByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/GamesByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameWnbaApi>>(),
            WnbaV3ScoresGamesByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresGamesBasicByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the quarter scores and final score, for simple applications.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasicWnbaApi>> WnbaV3ScoresGamesBasicByDateFinal(WnbaV3ScoresGamesBasicByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/ScoresBasicFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicWnbaApi>>(),
            WnbaV3ScoresGamesBasicByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicWnbaApi"/> of <see cref="WnbaV3ScoresGamesBasicByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the quarter scores and final score, for simple applications.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScoreBasicWnbaApi>, WnbaV3ScoresGamesBasicByDateFinalError>> WnbaV3ScoresGamesBasicByDateFinalAsResult(WnbaV3ScoresGamesBasicByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/ScoresBasicFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicWnbaApi>>(),
            WnbaV3ScoresGamesBasicByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresGamesBasicByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the quarter scores and full gane score, for simple applications, updated live.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasicWnbaApi>> WnbaV3ScoresGamesBasicByDateLiveFinal(WnbaV3ScoresGamesBasicByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicWnbaApi>>(),
            WnbaV3ScoresGamesBasicByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasicWnbaApi"/> of <see cref="WnbaV3ScoresGamesBasicByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the quarter scores and full gane score, for simple applications, updated live.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<ScoreBasicWnbaApi>, WnbaV3ScoresGamesBasicByDateLiveFinalError>> WnbaV3ScoresGamesBasicByDateLiveFinalAsResult(WnbaV3ScoresGamesBasicByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/ScoresBasic/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasicWnbaApi>>(),
            WnbaV3ScoresGamesBasicByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresPlayerDetailsByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerWnbaApi>> WnbaV3ScoresPlayerDetailsByActive(WnbaV3ScoresPlayerDetailsByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerWnbaApi>>(),
            WnbaV3ScoresPlayerDetailsByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerWnbaApi"/> of <see cref="WnbaV3ScoresPlayerDetailsByActiveError"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all active players.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerWnbaApi>, WnbaV3ScoresPlayerDetailsByActiveError>> WnbaV3ScoresPlayerDetailsByActiveAsResult(WnbaV3ScoresPlayerDetailsByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerWnbaApi>>(),
            WnbaV3ScoresPlayerDetailsByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresPlayerDetailsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available players by team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerWnbaApi>> WnbaV3ScoresPlayerDetailsByTeam(WnbaV3ScoresPlayerDetailsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/Players/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerWnbaApi>>(),
            WnbaV3ScoresPlayerDetailsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerWnbaApi"/> of <see cref="WnbaV3ScoresPlayerDetailsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available players by team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerWnbaApi>, WnbaV3ScoresPlayerDetailsByTeamError>> WnbaV3ScoresPlayerDetailsByTeamAsResult(WnbaV3ScoresPlayerDetailsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/Players/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerWnbaApi>>(),
            WnbaV3ScoresPlayerDetailsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonWnbaApi>> WnbaV3ScoresPlayerSeasonStats(WnbaV3ScoresPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonWnbaApi>>(),
            WnbaV3ScoresPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonWnbaApi"/> of <see cref="WnbaV3ScoresPlayerSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonWnbaApi>, WnbaV3ScoresPlayerSeasonStatsError>> WnbaV3ScoresPlayerSeasonStatsAsResult(WnbaV3ScoresPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonWnbaApi>>(),
            WnbaV3ScoresPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresPlayerSeasonStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season on a given team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonWnbaApi>> WnbaV3ScoresPlayerSeasonStatsByTeam(WnbaV3ScoresPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonWnbaApi>>(),
            WnbaV3ScoresPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonWnbaApi"/> of <see cref="WnbaV3ScoresPlayerSeasonStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season on a given team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonWnbaApi>, WnbaV3ScoresPlayerSeasonStatsByTeamError>> WnbaV3ScoresPlayerSeasonStatsByTeamAsResult(WnbaV3ScoresPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonWnbaApi>>(),
            WnbaV3ScoresPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresPreGameOddsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full game odds (spread, moneyline, total) for games on a given date. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoWnbaApi>> WnbaV3ScoresPreGameOddsByDate(WnbaV3ScoresPreGameOddsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/GameOddsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoWnbaApi>>(),
            WnbaV3ScoresPreGameOddsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoWnbaApi"/> of <see cref="WnbaV3ScoresPreGameOddsByDateError"/> instance.</returns>
    /// <remarks>
    /// Returns full game odds (spread, moneyline, total) for games on a given date. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoWnbaApi>, WnbaV3ScoresPreGameOddsByDateError>> WnbaV3ScoresPreGameOddsByDateAsResult(WnbaV3ScoresPreGameOddsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/GameOddsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoWnbaApi>>(),
            WnbaV3ScoresPreGameOddsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresPreGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game odds (spread, moneyline, total) for games on a given date. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoWnbaApi>> WnbaV3ScoresPreGameOddsLineMovement(WnbaV3ScoresPreGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/GameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoWnbaApi>>(),
            WnbaV3ScoresPreGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoWnbaApi"/> of <see cref="WnbaV3ScoresPreGameOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Returns the full-game odds (spread, moneyline, total) for games on a given date. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameInfoWnbaApi>, WnbaV3ScoresPreGameOddsLineMovementError>> WnbaV3ScoresPreGameOddsLineMovementAsResult(WnbaV3ScoresPreGameOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/GameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("gameid", request.Gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoWnbaApi>>(),
            WnbaV3ScoresPreGameOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), and broadcast information.
    /// </remarks>
    public Task<IReadOnlyList<GameWnbaApi>> WnbaV3ScoresSchedules(WnbaV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/Games/{Season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("Season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameWnbaApi>>(),
            WnbaV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameWnbaApi"/> of <see cref="WnbaV3ScoresSchedulesError"/> instance.</returns>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), and broadcast information.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<GameWnbaApi>, WnbaV3ScoresSchedulesError>> WnbaV3ScoresSchedulesAsResult(WnbaV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/Games/{Season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("Season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameWnbaApi>>(),
            WnbaV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SchedulesBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresSchedulesBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<IReadOnlyList<SchedulesBasic>> WnbaV3ScoresSchedulesBasic(WnbaV3ScoresSchedulesBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/SchedulesBasic/{Season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("Season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SchedulesBasic>>(),
            WnbaV3ScoresSchedulesBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SchedulesBasic"/> of <see cref="WnbaV3ScoresSchedulesBasicError"/> instance.</returns>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SchedulesBasic>, WnbaV3ScoresSchedulesBasicError>> WnbaV3ScoresSchedulesBasicAsResult(WnbaV3ScoresSchedulesBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/SchedulesBasic/{Season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("Season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SchedulesBasic>>(),
            WnbaV3ScoresSchedulesBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SeasonWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<SeasonWnbaApi> WnbaV3ScoresSeasonCurrent(WnbaV3ScoresSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SeasonWnbaApi>(),
            WnbaV3ScoresSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="SeasonWnbaApi"/> of <see cref="WnbaV3ScoresSeasonCurrentError"/> instance.</returns>
    /// <remarks>
    /// Year of the current season. This value changes at the start of the new league year. For leagues that run over two years, this is the year the season starts, not ends.
    /// </remarks>
    public Task<ApiResult<SeasonWnbaApi, WnbaV3ScoresSeasonCurrentError>> WnbaV3ScoresSeasonCurrentAsResult(WnbaV3ScoresSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SeasonWnbaApi>(),
            WnbaV3ScoresSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SportsbookWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresSportsbooksByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<IReadOnlyList<SportsbookWnbaApi>> WnbaV3ScoresSportsbooksByActive(WnbaV3ScoresSportsbooksByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SportsbookWnbaApi>>(),
            WnbaV3ScoresSportsbooksByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SportsbookWnbaApi"/> of <see cref="WnbaV3ScoresSportsbooksByActiveError"/> instance.</returns>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SportsbookWnbaApi>, WnbaV3ScoresSportsbooksByActiveError>> WnbaV3ScoresSportsbooksByActiveAsResult(WnbaV3ScoresSportsbooksByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SportsbookWnbaApi>>(),
            WnbaV3ScoresSportsbooksByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StadiumWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresStadiumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all stadiums in the league with capacity, surface, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<IReadOnlyList<StadiumWnbaApi>> WnbaV3ScoresStadiums(WnbaV3ScoresStadiumsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/Stadiums"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StadiumWnbaApi>>(),
            WnbaV3ScoresStadiumsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StadiumWnbaApi"/> of <see cref="WnbaV3ScoresStadiumsError"/> instance.</returns>
    /// <remarks>
    /// Returns all stadiums in the league with capacity, surface, latitude/longitude, city and state (and where applicable country.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<StadiumWnbaApi>, WnbaV3ScoresStadiumsError>> WnbaV3ScoresStadiumsAsResult(WnbaV3ScoresStadiumsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/Stadiums"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StadiumWnbaApi>>(),
            WnbaV3ScoresStadiumsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresStandingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Includes regular season standings in division and conference, from which postseason seeding can be derived.
    /// </remarks>
    public Task WnbaV3ScoresStandings(WnbaV3ScoresStandingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/Standings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            WnbaV3ScoresStandingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="VoidResponse"/> of <see cref="WnbaV3ScoresStandingsError"/> instance.</returns>
    /// <remarks>
    /// Includes regular season standings in division and conference, from which postseason seeding can be derived.
    /// </remarks>
    public Task<ApiResult<VoidResponse, WnbaV3ScoresStandingsError>> WnbaV3ScoresStandingsAsResult(WnbaV3ScoresStandingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/Standings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            WnbaV3ScoresStandingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresTeamGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a games on a given date, delivered as each game concludes.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameWnbaApi>> WnbaV3ScoresTeamGameStatsByDateFinal(WnbaV3ScoresTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameWnbaApi>>(),
            WnbaV3ScoresTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameWnbaApi"/> of <see cref="WnbaV3ScoresTeamGameStatsByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a games on a given date, delivered as each game concludes.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameWnbaApi>, WnbaV3ScoresTeamGameStatsByDateFinalError>> WnbaV3ScoresTeamGameStatsByDateFinalAsResult(WnbaV3ScoresTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/TeamGameStatsByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameWnbaApi>>(),
            WnbaV3ScoresTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresTeamGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for all games on a given date, both live and post-game.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameWnbaApi>> WnbaV3ScoresTeamGameStatsByDateLiveFinal(WnbaV3ScoresTeamGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/TeamGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameWnbaApi>>(),
            WnbaV3ScoresTeamGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameWnbaApi"/> of <see cref="WnbaV3ScoresTeamGameStatsByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for all games on a given date, both live and post-game.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameWnbaApi>, WnbaV3ScoresTeamGameStatsByDateLiveFinalError>> WnbaV3ScoresTeamGameStatsByDateLiveFinalAsResult(WnbaV3ScoresTeamGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/TeamGameStatsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameWnbaApi>>(),
            WnbaV3ScoresTeamGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresTeamProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<TeamWnbaApi>> WnbaV3ScoresTeamProfilesAll(WnbaV3ScoresTeamProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/Teams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamWnbaApi>>(),
            WnbaV3ScoresTeamProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamWnbaApi"/> of <see cref="WnbaV3ScoresTeamProfilesAllError"/> instance.</returns>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamWnbaApi>, WnbaV3ScoresTeamProfilesAllError>> WnbaV3ScoresTeamProfilesAllAsResult(WnbaV3ScoresTeamProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/Teams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamWnbaApi>>(),
            WnbaV3ScoresTeamProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonWnbaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="WnbaV3ScoresTeamSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<IReadOnlyList<TeamSeasonWnbaApi>> WnbaV3ScoresTeamSeasonStats(WnbaV3ScoresTeamSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/wnba/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonWnbaApi>>(),
            WnbaV3ScoresTeamSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeasonWnbaApi"/> of <see cref="WnbaV3ScoresTeamSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamSeasonWnbaApi>, WnbaV3ScoresTeamSeasonStatsError>> WnbaV3ScoresTeamSeasonStatsAsResult(WnbaV3ScoresTeamSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/wnba/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeasonWnbaApi>>(),
            WnbaV3ScoresTeamSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
