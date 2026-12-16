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
using SportsDataIo.Requests.MmaV3Odds;

namespace SportsDataIo.Api;

public sealed class MmaV3Odds
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MmaV3Odds(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Betting Events - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventMmaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsBettingEventsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given fight event (i.e. card of fights), from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEventMmaApi>> MmaV3OddsBettingEventsByEvent(MmaV3OddsBettingEventsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/BettingEventsByEvent/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventMmaApi>>(),
            MmaV3OddsBettingEventsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventMmaApi"/> of <see cref="MmaV3OddsBettingEventsByEventError"/> instance.</returns>
    /// <remarks>
    /// The list of current BettingEvents for the given fight event (i.e. card of fights), from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventMmaApi>, MmaV3OddsBettingEventsByEventError>> MmaV3OddsBettingEventsByEventAsResult(MmaV3OddsBettingEventsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/BettingEventsByEvent/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventMmaApi>>(),
            MmaV3OddsBettingEventsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventMmaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsBettingEventsUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all BettingEvents that are currently scheduled and that have associated FightIds.
    /// </remarks>
    public Task<IReadOnlyList<BettingEventMmaApi>> MmaV3OddsBettingEventsUpcoming(MmaV3OddsBettingEventsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/UpcomingBettingEvents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventMmaApi>>(),
            MmaV3OddsBettingEventsUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Events - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEventMmaApi"/> of <see cref="MmaV3OddsBettingEventsUpcomingError"/> instance.</returns>
    /// <remarks>
    /// A list of all BettingEvents that are currently scheduled and that have associated FightIds.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingEventMmaApi>, MmaV3OddsBettingEventsUpcomingError>> MmaV3OddsBettingEventsUpcomingAsResult(MmaV3OddsBettingEventsUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/UpcomingBettingEvents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEventMmaApi>>(),
            MmaV3OddsBettingEventsUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Fighter Props - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketMmaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsBettingFighterPropsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player (Fighter) Props type only. Ideal if your application will only ever require Player Props, but if you also want Fight Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketMmaApi>> MmaV3OddsBettingFighterPropsByEvent(MmaV3OddsBettingFighterPropsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/BettingFighterPropsByEvent/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketMmaApi>>(),
            MmaV3OddsBettingFighterPropsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Fighter Props - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketMmaApi"/> of <see cref="MmaV3OddsBettingFighterPropsByEventError"/> instance.</returns>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player (Fighter) Props type only. Ideal if your application will only ever require Player Props, but if you also want Fight Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketMmaApi>, MmaV3OddsBettingFighterPropsByEventError>> MmaV3OddsBettingFighterPropsByEventAsResult(MmaV3OddsBettingFighterPropsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/BettingFighterPropsByEvent/{eventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventId", request.EventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketMmaApi>>(),
            MmaV3OddsBettingFighterPropsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketMmaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<BettingMarketMmaApi> MmaV3OddsBettingMarket(MmaV3OddsBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketMmaApi>(),
            MmaV3OddsBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingMarketMmaApi"/> of <see cref="MmaV3OddsBettingMarketError"/> instance.</returns>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<ApiResult<BettingMarketMmaApi, MmaV3OddsBettingMarketError>> MmaV3OddsBettingMarketAsResult(MmaV3OddsBettingMarketRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("marketId", request.MarketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketMmaApi>(),
            MmaV3OddsBettingMarketError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketMmaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsBettingMarketsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Fight Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketMmaApi>> MmaV3OddsBettingMarketsByEvent(MmaV3OddsBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/BettingMarketsByBettingEvent/{bettingEventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("bettingEventId", request.BettingEventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketMmaApi>>(),
            MmaV3OddsBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketMmaApi"/> of <see cref="MmaV3OddsBettingMarketsByEventError"/> instance.</returns>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Fight Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketMmaApi>, MmaV3OddsBettingMarketsByEventError>> MmaV3OddsBettingMarketsByEventAsResult(MmaV3OddsBettingMarketsByEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/BettingMarketsByBettingEvent/{bettingEventId}"),
            [new TemplateParam("format", request.Format), new TemplateParam("bettingEventId", request.BettingEventId)],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketMmaApi>>(),
            MmaV3OddsBettingMarketsByEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketMmaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsBettingMarketsByMarketTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarketMmaApi>> MmaV3OddsBettingMarketsByMarketType(MmaV3OddsBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeId}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeId", request.MarketTypeId),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketMmaApi>>(),
            MmaV3OddsBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarketMmaApi"/> of <see cref="MmaV3OddsBettingMarketsByMarketTypeError"/> instance.</returns>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BettingMarketMmaApi>, MmaV3OddsBettingMarketsByMarketTypeError>> MmaV3OddsBettingMarketsByMarketTypeAsResult(MmaV3OddsBettingMarketsByMarketTypeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeId}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("eventId", request.EventId),
                new TemplateParam("marketTypeId", request.MarketTypeId),
            ],
            [new Param("include", request.Include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarketMmaApi>>(),
            MmaV3OddsBettingMarketsByMarketTypeError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingEntityMetadataCollectionMmaApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsBettingMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<BettingEntityMetadataCollectionMmaApi> MmaV3OddsBettingMetadata(MmaV3OddsBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollectionMmaApi>(),
            MmaV3OddsBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BettingEntityMetadataCollectionMmaApi"/> of <see cref="MmaV3OddsBettingMetadataError"/> instance.</returns>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<ApiResult<BettingEntityMetadataCollectionMmaApi, MmaV3OddsBettingMetadataError>> MmaV3OddsBettingMetadataAsResult(MmaV3OddsBettingMetadataRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollectionMmaApi>(),
            MmaV3OddsBettingMetadataError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Event Fight Odds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsEventFightOddsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns basic fight odds (e.g. moneyline) for all fights in a given event. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<EventOdds> MmaV3OddsEventFightOdds(MmaV3OddsEventFightOddsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/EventOdds/{eventid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventid", request.Eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventOdds>(),
            MmaV3OddsEventFightOddsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Event Fight Odds
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EventOdds"/> of <see cref="MmaV3OddsEventFightOddsError"/> instance.</returns>
    /// <remarks>
    /// Returns basic fight odds (e.g. moneyline) for all fights in a given event. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<ApiResult<EventOdds, MmaV3OddsEventFightOddsError>> MmaV3OddsEventFightOddsAsResult(MmaV3OddsEventFightOddsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/EventOdds/{eventid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventid", request.Eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventOdds>(),
            MmaV3OddsEventFightOddsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Event Fight Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventOdds"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsEventFightOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns basic fight odds (e.g. moneyline) for all fights in a given event. Returns the full line movement for the fights. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<EventOdds> MmaV3OddsEventFightOddsLineMovement(MmaV3OddsEventFightOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/EventOddsLineMovement/{eventid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventid", request.Eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventOdds>(),
            MmaV3OddsEventFightOddsLineMovementError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Event Fight Odds Line Movement
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EventOdds"/> of <see cref="MmaV3OddsEventFightOddsLineMovementError"/> instance.</returns>
    /// <remarks>
    /// Returns basic fight odds (e.g. moneyline) for all fights in a given event. Returns the full line movement for the fights. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<ApiResult<EventOdds, MmaV3OddsEventFightOddsLineMovementError>> MmaV3OddsEventFightOddsLineMovementAsResult(MmaV3OddsEventFightOddsLineMovementRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/EventOddsLineMovement/{eventid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventid", request.Eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventOdds>(),
            MmaV3OddsEventFightOddsLineMovementError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3OddsSportsbooksByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<IReadOnlyList<SportsbookWnbaApi>> MmaV3OddsSportsbooksByActive(MmaV3OddsSportsbooksByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SportsbookWnbaApi>>(),
            MmaV3OddsSportsbooksByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Sportsbooks - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SportsbookWnbaApi"/> of <see cref="MmaV3OddsSportsbooksByActiveError"/> instance.</returns>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<SportsbookWnbaApi>, MmaV3OddsSportsbooksByActiveError>> MmaV3OddsSportsbooksByActiveAsResult(MmaV3OddsSportsbooksByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SportsbookWnbaApi>>(),
            MmaV3OddsSportsbooksByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
