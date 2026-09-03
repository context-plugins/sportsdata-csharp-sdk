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
using SportsDataIo.Models.Enums;

namespace SportsDataIo.Api;

public sealed class CfbV3Odds
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CfbV3Odds(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2020-10-17&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingEventsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given date, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent2>> CfbV3OddsBettingEventsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent2>>(),
            CfbV3OddsBettingEventsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season&lt;br&gt;Examples: &lt;code&gt;2021&lt;/code&gt;, &lt;code&gt;2022&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingEventsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given season, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent2>> CfbV3OddsBettingEventsBySeason(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent2>>(),
            CfbV3OddsBettingEventsBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Futures - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season&lt;br&gt;Examples: &lt;code&gt;2020&lt;/code&gt;, &lt;code&gt;2021&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingFuturesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement.
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent2>> CfbV3OddsBettingFuturesBySeason(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingFuturesBySeason/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent2>>(),
            CfbV3OddsBettingFuturesBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Futures - by Season [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season&lt;br&gt;Examples: &lt;code&gt;2020&lt;/code&gt;, &lt;code&gt;2021&lt;/code&gt;, etc.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingFuturesBySeasonSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent2>> CfbV3OddsBettingFuturesBySeasonSportsbookGroup(Format format,
        string season,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingFuturesBySeason/{season}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent2>>(),
            CfbV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The MarketId of the desired market for which to pull all outcomes/bets.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<BettingMarket> CfbV3OddsBettingMarket(Format format,
        string marketId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", format), new TemplateParam("marketId", marketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket>(),
            CfbV3OddsBettingMarketErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The MarketId of the desired market for which to pull all outcomes/bets.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarket> CfbV3OddsBettingMarketSportsbookGroup(Format format,
        string marketId,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("marketId", marketId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket>(),
            CfbV3OddsBettingMarketSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets).</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMarketsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> CfbV3OddsBettingMarketsByEvent(Format format,
        string eventId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", format), new TemplateParam("eventId", eventId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            CfbV3OddsBettingMarketsByEventErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets).</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMarketsByEventSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> CfbV3OddsBettingMarketsByEventSportsbookGroup(Format format,
        string eventId,
        string sportsbookgroup,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("eventId", eventId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            CfbV3OddsBettingMarketsByEventSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Game
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of the desired game for which to pull all betting markets (includes outcomes/bets).</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMarketsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> CfbV3OddsBettingMarketsByGame(Format format,
        string gameid,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarketsByGameID/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            CfbV3OddsBettingMarketsByGameErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of the desired game for which to pull all betting markets (includes outcomes/bets).</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMarketsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> CfbV3OddsBettingMarketsByGameSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarketsByGameID/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            CfbV3OddsBettingMarketsByGameSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets).</param>
    /// <param name="marketTypeId">The Market Type ID of the desired MarketTypes to pull. Some common types include: &lt;code&gt;1&lt;/code&gt; for Game Lines, &lt;code&gt;2&lt;/code&gt; for Player Props, &lt;code&gt;3&lt;/code&gt; for Team Props, &lt;code&gt;6&lt;/code&gt; for Game Props</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMarketsByMarketTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> CfbV3OddsBettingMarketsByMarketType(Format format,
        string eventId,
        string marketTypeId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [new TemplateParam("format", format),
                new TemplateParam("eventId", eventId),
                new TemplateParam("marketTypeID", marketTypeId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            CfbV3OddsBettingMarketsByMarketTypeErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets).</param>
    /// <param name="marketTypeId">The Market Type ID of the desired MarketTypes to pull. Some common types include: &lt;code&gt;1&lt;/code&gt; for Game Lines, &lt;code&gt;2&lt;/code&gt; for Player Props, &lt;code&gt;3&lt;/code&gt; for Team Props, &lt;code&gt;6&lt;/code&gt; for Game Props</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> CfbV3OddsBettingMarketsByMarketTypeSportsbookGroup(Format format,
        string eventId,
        string marketTypeId,
        string sportsbookgroup,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("eventId", eventId),
                new TemplateParam("marketTypeID", marketTypeId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            CfbV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingEntityMetadataCollection"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<BettingEntityMetadataCollection> CfbV3OddsBettingMetadata(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollection>(),
            CfbV3OddsBettingMetadataErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Player Props - by Game
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameId">The unique GameID of the game in question.</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;  &lt;b&gt;Important Note:&lt;/b&gt; the default parameter of available is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;  Possible values include: &lt;br&gt;&lt;br&gt; &lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt; &lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingPlayerPropsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> CfbV3OddsBettingPlayerPropsByGame(Format format,
        string gameId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingPlayerPropsByGameID/{gameId}"),
            [new TemplateParam("format", format), new TemplateParam("gameId", gameId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            CfbV3OddsBettingPlayerPropsByGameErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Player Props - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameId">The unique GameID of the game in question.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;  &lt;b&gt;Important Note:&lt;/b&gt; the default parameter of available is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;  Possible values include: &lt;br&gt;&lt;br&gt; &lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt; &lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingPlayerPropsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> CfbV3OddsBettingPlayerPropsByGameSportsbookGroup(Format format,
        string gameId,
        string sportsbookgroup,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingPlayerPropsByGameID/{gameId}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameId", gameId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            CfbV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Results - by Market
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">BettingMarketID of the market for which you would like to see resulted outcomes. Valid example ID &lt;code&gt;17819&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketResult"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingResultsByMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost.
    /// </remarks>
    public Task<BettingMarketResult> CfbV3OddsBettingResultsByMarket(Format format,
        string marketId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingMarketResults/{marketId}"),
            [new TemplateParam("format", format), new TemplateParam("marketId", marketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResult>(),
            CfbV3OddsBettingResultsByMarketErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Results - by Market [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">BettingMarketID of the market for which you would like to see resulted outcomes. Valid example ID &lt;code&gt;17819&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketResult"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingResultsByMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarketResult> CfbV3OddsBettingResultsByMarketSportsbookGroup(Format format,
        string marketId,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingResultsByMarket/{marketId}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("marketId", marketId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResult>(),
            CfbV3OddsBettingResultsByMarketSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Splits - by Betting Market
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The MarketId of the desired market for which to pull splits.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketSplit"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingSplitsByBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each outcome type available in this market. This specific endpoint will return the movement from this market as well as the most recent.
    /// </remarks>
    public Task<BettingMarketSplit> CfbV3OddsBettingSplitsByBettingMarket(Format format,
        string marketId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingSplitsByMarketId/{marketId}"),
            [new TemplateParam("format", format), new TemplateParam("marketId", marketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketSplit>(),
            CfbV3OddsBettingSplitsByBettingMarketErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Splits - by Game
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The ID of the game for which you want to receive splits for. Example &lt;code&gt;11778&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GameBettingSplit2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingSplitsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each market and their respective outcome types available in this game. This specific endpoint will return current splits for each available market and no line movement.
    /// </remarks>
    public Task<GameBettingSplit2> CfbV3OddsBettingSplitsByGame(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/BettingSplitsByGameId/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GameBettingSplit2>(),
            CfbV3OddsBettingSplitsByGameErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Trends - by Matchup
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team. &lt;br&gt; Examples: &lt;code&gt;MIA&lt;/code&gt;, &lt;code&gt;ND&lt;/code&gt;, &lt;code&gt;PITT&lt;/code&gt;, etc.</param>
    /// <param name="opponent">The abbreviation of the requested opponent. &lt;br&gt; Examples: &lt;code&gt;MIA&lt;/code&gt;, &lt;code&gt;ND&lt;/code&gt;, &lt;code&gt;PITT&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchupTrends4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingTrendsByMatchupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns trends data for a given pairing of teams. Will return data even if the teams are not set to play this season. Intended for use on a specific game, though it will work for other comparisons if applicable.
    /// </remarks>
    public Task<MatchupTrends4> CfbV3OddsBettingTrendsByMatchup(Format format,
        string team,
        string opponent,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/MatchupTrends/{team}/{opponent}"),
            [new TemplateParam("format", format),
                new TemplateParam("team", team),
                new TemplateParam("opponent", opponent)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchupTrends4>(),
            CfbV3OddsBettingTrendsByMatchupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Trends - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team. &lt;br&gt; Examples: &lt;code&gt;MIA&lt;/code&gt;, &lt;code&gt;ND&lt;/code&gt;, &lt;code&gt;PITT&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamTrends2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsBettingTrendsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes recent team trends and performance against betting data in recent sets of games.
    /// </remarks>
    public Task<TeamTrends2> CfbV3OddsBettingTrendsByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/TeamTrends/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTrends2>(),
            CfbV3OddsBettingTrendsByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds - by Week
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season, with optional season type. &lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s). &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsInGameOddsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsInGameOddsByWeek(Format format,
        string season,
        string week,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/LiveGameOddsByWeek/{season}/{week}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsInGameOddsByWeekErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds - by Week [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season, with optional season type. &lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s). &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsInGameOddsByWeekSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsInGameOddsByWeekSportsbookGroup(Format format,
        string season,
        string week,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/InGameOddsByWeek/{season}/{week}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsInGameOddsByWeekSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds Line Movement
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an CFB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;8487&lt;/code&gt; or &lt;code&gt;8657&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsInGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsInGameOddsLineMovement(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/LiveGameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsInGameOddsLineMovementErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an CFB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;8487&lt;/code&gt; or &lt;code&gt;8657&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsInGameOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsInGameOddsLineMovementSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/InGameLineMovement/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsInGameOddsLineMovementSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an CFB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;8487&lt;/code&gt; or &lt;code&gt;8657&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResult4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games in a given week and season. This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoResult4>> CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/InGameLineMovementWithResulting/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResult4>>(),
            CfbV3OddsInGameOddsLineMovementWithResultingSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Period Game Odds - by Week
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season, with optional season type. &lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s). &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsPeriodGameOddsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games in a given week and season. Non-full-game means 1st-half or 1st-quarter, for example, rather than full game. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsPeriodGameOddsByWeek(Format format,
        string season,
        string week,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/AlternateMarketGameOddsByWeek/{season}/{week}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsPeriodGameOddsByWeekErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Period Game Odds Line Movement
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an CFB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;8487&lt;/code&gt; or &lt;code&gt;8657&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsPeriodGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games in a given week and season. Non-full-game means 1st-half or 1st-quarter, for example, rather than full game. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsPeriodGameOddsLineMovement(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/AlternateMarketGameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsPeriodGameOddsLineMovementErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game and Period Game Odds - by Week [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season, with optional season type. &lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s). &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game and non-full-game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroup(Format format,
        string season,
        string week,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/PreGameOddsByWeek/{season}/{week}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsPreGameAndPeriodGameOddsByWeekSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an CFB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;8487&lt;/code&gt; or &lt;code&gt;8657&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the game odds ( for games in a given week and season. In this endpoint both full-game and partial-game odds are included. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/PreGameOddsLineMovement/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an CFB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;8487&lt;/code&gt; or &lt;code&gt;8657&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResult4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the game odds ( for games in a given week and season. In this endpoint both full-game and partial-game odds are included. This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoResult4>> CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/PreGameOddsLineMovementWithResulting/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResult4>>(),
            CfbV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game Odds - by Week
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season, with optional season type. &lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2018POST&lt;/code&gt;, etc.</param>
    /// <param name="week">The week of the game(s). &lt;br&gt;Examples: &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsPreGameOddsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsPreGameOddsByWeek(Format format,
        string season,
        string week,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/GameOddsByWeek/{season}/{week}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsPreGameOddsByWeekErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an CFB game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;8487&lt;/code&gt; or &lt;code&gt;8657&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsPreGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games in a given week and season. Non-full-game means 1st-half or 1st-quarter, for example, rather than full game. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo4>> CfbV3OddsPreGameOddsLineMovement(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/GameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo4>>(),
            CfbV3OddsPreGameOddsLineMovementErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Sportsbooks - by Active
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Sportsbook"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="CfbV3OddsSportsbooksByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<IReadOnlyList<Sportsbook>> CfbV3OddsSportsbooksByActive(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/cfb/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Sportsbook>>(),
            CfbV3OddsSportsbooksByActiveErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
