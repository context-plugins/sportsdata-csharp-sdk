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

public sealed class NhlV3Odds
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NhlV3Odds(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Betting Events - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2020-02-15&lt;/code&gt;, &lt;code&gt;2020-02-23&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingEventsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given date, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent1>> NhlV3OddsBettingEventsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingEventsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent1>>(),
            NhlV3OddsBettingEventsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Events - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2020&lt;/code&gt;, &lt;code&gt;2020PRE&lt;/code&gt;, &lt;code&gt;2020POST&lt;/code&gt;, &lt;code&gt;2020STAR&lt;/code&gt;, &lt;code&gt;2021&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingEventsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given season, from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent1>> NhlV3OddsBettingEventsBySeason(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingEvents/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent1>>(),
            NhlV3OddsBettingEventsBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Futures - by Season
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season &lt;br&gt;Examples: &lt;code&gt;2020&lt;/code&gt;, &lt;code&gt;2021&lt;/code&gt;, etc</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingFuturesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement.
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent1>> NhlV3OddsBettingFuturesBySeason(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingFuturesBySeason/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent1>>(),
            NhlV3OddsBettingFuturesBySeasonErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Futures - by Season [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season &lt;br&gt;Examples: &lt;code&gt;2020&lt;/code&gt;, &lt;code&gt;2021&lt;/code&gt;, etc</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingFuturesBySeasonSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns available Futures markets for the given season. Does not include line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent1>> NhlV3OddsBettingFuturesBySeasonSportsbookGroup(Format format,
        string season,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingFuturesBySeason/{season}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent1>>(),
            NhlV3OddsBettingFuturesBySeasonSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The MarketId of the desired market for which to pull all outcomes/bets. Valid entries include: &lt;code&gt;421&lt;/code&gt;, &lt;code&gt;1041&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<BettingMarket> NhlV3OddsBettingMarket(Format format,
        string marketId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", format), new TemplateParam("marketId", marketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket>(),
            NhlV3OddsBettingMarketErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Market [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The MarketId of the desired market for which to pull all outcomes/bets. Valid entries include: &lt;code&gt;421&lt;/code&gt;, &lt;code&gt;1041&lt;/code&gt;, etc.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<BettingMarket> NhlV3OddsBettingMarketSportsbookGroup(Format format,
        string marketId,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarket/{marketId}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("marketId", marketId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket>(),
            NhlV3OddsBettingMarketSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets). Valid entries include: &lt;code&gt;134&lt;/code&gt;, &lt;code&gt;155&lt;/code&gt;, etc.</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMarketsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NhlV3OddsBettingMarketsByEvent(Format format,
        string eventId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarkets/{eventId}"),
            [new TemplateParam("format", format), new TemplateParam("eventId", eventId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NhlV3OddsBettingMarketsByEventErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Event [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets). Valid entries include: &lt;code&gt;134&lt;/code&gt;, &lt;code&gt;155&lt;/code&gt;, etc.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMarketsByEventSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets and available outcomes for a given BettingEventID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NhlV3OddsBettingMarketsByEventSportsbookGroup(Format format,
        string eventId,
        string sportsbookgroup,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarketsByEvent/{eventId}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("eventId", eventId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NhlV3OddsBettingMarketsByEventSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Game
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameId">The GameID of the desired game for which to pull all betting markets (includes outcomes/bets). Valid entries include: &lt;code&gt;14814&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMarketsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NhlV3OddsBettingMarketsByGame(Format format,
        string gameId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarketsByGameID/{gameID}"),
            [new TemplateParam("format", format), new TemplateParam("gameID", gameId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NhlV3OddsBettingMarketsByGameErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameId">The GameID of the desired game for which to pull all betting markets (includes outcomes/bets). Valid entries include: &lt;code&gt;14814&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMarketsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Team Props) and available outcomes for a given GameID. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NhlV3OddsBettingMarketsByGameSportsbookGroup(Format format,
        string gameId,
        string sportsbookgroup,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarketsByGameID/{gameID}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameID", gameId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NhlV3OddsBettingMarketsByGameSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets). Valid entries include: &lt;code&gt;134&lt;/code&gt;, &lt;code&gt;155&lt;/code&gt;, etc.</param>
    /// <param name="marketTypeId">The Market Type ID of the desired MarketTypes to pull. Some common types include: &lt;code&gt;1&lt;/code&gt; for <c>Game Lines</c> &lt;code&gt;2&lt;/code&gt; for <c>Player Props</c> &lt;code&gt;3&lt;/code&gt; for <c>Team Props</c> &lt;code&gt;6&lt;/code&gt; for <c>Game Props</c></param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMarketsByMarketTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NhlV3OddsBettingMarketsByMarketType(Format format,
        string eventId,
        string marketTypeId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}"),
            [new TemplateParam("format", format),
                new TemplateParam("eventId", eventId),
                new TemplateParam("marketTypeID", marketTypeId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NhlV3OddsBettingMarketsByMarketTypeErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Market Type [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The EventId of the desired event/game for which to pull all betting markets (includes outcomes/bets). Valid entries include: &lt;code&gt;134&lt;/code&gt;, &lt;code&gt;155&lt;/code&gt;, etc.</param>
    /// <param name="marketTypeId">The Market Type ID of the desired MarketTypes to pull. Some common types include: &lt;code&gt;1&lt;/code&gt; for <c>Game Lines</c> &lt;code&gt;2&lt;/code&gt; for <c>Player Props</c> &lt;code&gt;3&lt;/code&gt; for <c>Team Props</c> &lt;code&gt;6&lt;/code&gt; for <c>Game Props</c></param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NhlV3OddsBettingMarketsByMarketTypeSportsbookGroup(Format format,
        string eventId,
        string marketTypeId,
        string sportsbookgroup,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeID}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("eventId", eventId),
                new TemplateParam("marketTypeID", marketTypeId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NhlV3OddsBettingMarketsByMarketTypeSportsbookGroupErrorResponse.Instance,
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
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<BettingEntityMetadataCollection> NhlV3OddsBettingMetadata(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/Bettingmetadata"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollection>(),
            NhlV3OddsBettingMetadataErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Player Props - by Game
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameId">The unique GameID of the game in question.</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingPlayerPropsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NhlV3OddsBettingPlayerPropsByGame(Format format,
        string gameId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingPlayerPropsByGameID/{gameId}"),
            [new TemplateParam("format", format), new TemplateParam("gameId", gameId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NhlV3OddsBettingPlayerPropsByGameErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Player Props - by Game [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameId">The unique GameID of the game in question.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingPlayerPropsByGameSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player Props type only. Ideal if your application will only ever require Player Props, but if you also want Team Props etc. it is recommended to use the by Market Type endpoint. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket>> NhlV3OddsBettingPlayerPropsByGameSportsbookGroup(Format format,
        string gameId,
        string sportsbookgroup,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingPlayerPropsByGameID/{gameId}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameId", gameId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket>>(),
            NhlV3OddsBettingPlayerPropsByGameSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Results - by Market
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The MarketId of the desired market for which to pull all outcomes/bets.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketResult"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingResultsByMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Provide a market ID that supports resulting (i.e. has a ResultType) and this endpoint will return a result: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost.
    /// </remarks>
    public Task<BettingMarketResult> NhlV3OddsBettingResultsByMarket(Format format,
        string marketId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingMarketResults/{marketId}"),
            [new TemplateParam("format", format), new TemplateParam("marketId", marketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResult>(),
            NhlV3OddsBettingResultsByMarketErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Results - by Market [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The MarketId of the desired market for which to pull all outcomes/bets.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketResult"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingResultsByMarketSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all outcomes under this market which have a result type associated. Will return empty list if resulting has not yet processed for the given game. Resulting processes shortly after game closing.
    /// </remarks>
    public Task<BettingMarketResult> NhlV3OddsBettingResultsByMarketSportsbookGroup(Format format,
        string marketId,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingResultsByMarket/{marketId}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("marketId", marketId),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketResult>(),
            NhlV3OddsBettingResultsByMarketSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Splits - by Betting Market
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The MarketId of the desired market for which to pull splits. MarketIds are pulled from the Betting Markets endpoints.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarketSplit"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingSplitsByBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each outcome type available in this market. This specific endpoint will return the movement from this market as well as the most recent.
    /// </remarks>
    public Task<BettingMarketSplit> NhlV3OddsBettingSplitsByBettingMarket(Format format,
        string marketId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingSplitsByMarketId/{marketId}"),
            [new TemplateParam("format", format), new TemplateParam("marketId", marketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarketSplit>(),
            NhlV3OddsBettingSplitsByBettingMarketErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Splits - by Game
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameId">The ID of the game for which you want to receive splits for. GameIds are pulled from the Schedules and Games by Date endpoints.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GameBettingSplit1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingSplitsByGameError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// List of Money and Bet Percentage splits for each market and their respective outcome types available in this game. This specific endpoint will return current splits for each available market and no line movement.
    /// </remarks>
    public Task<GameBettingSplit1> NhlV3OddsBettingSplitsByGame(Format format,
        string gameId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/BettingSplitsByGameId/{gameId}"),
            [new TemplateParam("format", format), new TemplateParam("gameId", gameId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GameBettingSplit1>(),
            NhlV3OddsBettingSplitsByGameErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Trends - by Matchup
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team. &lt;br&gt; Examples: &lt;code&gt;PHI&lt;/code&gt;, &lt;code&gt;MIN&lt;/code&gt;, &lt;code&gt;DET&lt;/code&gt;, etc.</param>
    /// <param name="opponent">The abbreviation of the requested opponent. &lt;br&gt; Examples: &lt;code&gt;PHI&lt;/code&gt;, &lt;code&gt;MIN&lt;/code&gt;, &lt;code&gt;DET&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MatchupTrends3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingTrendsByMatchupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns trends data for a given pairing of teams. Will return data even if the teams are not set to play this season. Intended for use on a specific game, though it will work for other comparisons if applicable.
    /// </remarks>
    public Task<MatchupTrends3> NhlV3OddsBettingTrendsByMatchup(Format format,
        string team,
        string opponent,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/MatchupTrends/{team}/{opponent}"),
            [new TemplateParam("format", format),
                new TemplateParam("team", team),
                new TemplateParam("opponent", opponent)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<MatchupTrends3>(),
            NhlV3OddsBettingTrendsByMatchupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Trends - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">The abbreviation of the requested team. &lt;br&gt; Examples: &lt;code&gt;PHI&lt;/code&gt;, &lt;code&gt;MIN&lt;/code&gt;, &lt;code&gt;DET&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TeamTrends1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsBettingTrendsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Describes recent team trends and performance against betting data in recent sets of games.
    /// </remarks>
    public Task<TeamTrends1> NhlV3OddsBettingTrendsByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/TeamTrends/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TeamTrends1>(),
            NhlV3OddsBettingTrendsByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-11-20&lt;/code&gt;, &lt;code&gt;2018-11-23&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsInGameOddsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsInGameOddsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/LiveGameOddsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsInGameOddsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds - by Date [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-11-20&lt;/code&gt;, &lt;code&gt;2018-11-23&lt;/code&gt;.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsInGameOddsByDateSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Only returns the most recently seen odds, not inclusive of line movement. As this is in-game, it will only return results while the game is in progress. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsInGameOddsByDateSportsbookGroup(Format format,
        string date,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/InGameOddsByDate/{date}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("date", date),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsInGameOddsByDateSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds Line Movement
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;13096&lt;/code&gt; or &lt;code&gt;13110&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsInGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsInGameOddsLineMovement(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/LiveGameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsInGameOddsLineMovementErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;13096&lt;/code&gt; or &lt;code&gt;13110&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsInGameOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsInGameOddsLineMovementSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/InGameLineMovement/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsInGameOddsLineMovementSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// In-Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;13096&lt;/code&gt; or &lt;code&gt;13110&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResult3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns in-play game odds (spread, moneyline, total) for games on a given date. This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoResult3>> NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/InGameLineMovementWithResulting/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResult3>>(),
            NhlV3OddsInGameOddsLineMovementWithResultingSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Period Game Odds - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-11-20&lt;/code&gt;, &lt;code&gt;2018-11-23&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsPeriodGameOddsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games on a given date. Non-full-game means 1st-period or, for example, rather than full game. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsPeriodGameOddsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/AlternateMarketGameOddsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsPeriodGameOddsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Period Game Odds Line Movement
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;13096&lt;/code&gt; or &lt;code&gt;13110&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsPeriodGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games on a given date. Non-full-game means 1st-period, for example, rather than full game. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsPeriodGameOddsLineMovement(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/AlternateMarketGameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsPeriodGameOddsLineMovementErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game and Period Game Odds - by Date [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-11-20&lt;/code&gt;, &lt;code&gt;2018-11-23&lt;/code&gt;.</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the full-game and non-full-game odds (spread, moneyline, total) for games in a given week and season. Only returns the most recently seen odds, not inclusive of line movement. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroup(Format format,
        string date,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/PreGameOddsByDate/{date}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("date", date),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsPreGameAndPeriodGameOddsByDateSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;13096&lt;/code&gt; or &lt;code&gt;13110&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the game odds ( for games on a given date. In this endpoint both full-game and partial-game odds are included. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/PreGameOddsLineMovement/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsPreGameAndPeriodGameOddsLineMovementSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game and Period Game Odds Line Movement with Resulting [Sportsbook Group]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;13096&lt;/code&gt; or &lt;code&gt;13110&lt;/code&gt;</param>
    /// <param name="sportsbookgroup">The name of the Sportsbook grouping. &lt;br&gt;Examples: &lt;code&gt;G1100&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfoResult3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the game odds ( for games on a given date. In this endpoint both full-game and partial-game odds are included. This also includes Resulting: for markets with a ResultType, each line will be graded and it will be determined whether the bet would have won or lost. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line. A Sportsbook Group must be specified as a URL parameter.
    /// </remarks>
    public Task<IReadOnlyList<GameInfoResult3>> NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroup(Format format,
        string gameid,
        string sportsbookgroup,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/PreGameOddsLineMovementWithResulting/{gameid}/{sportsbookgroup}"),
            [new TemplateParam("format", format),
                new TemplateParam("gameid", gameid),
                new TemplateParam("sportsbookgroup", sportsbookgroup)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfoResult3>>(),
            NhlV3OddsPreGameAndPeriodGameOddsLineMovementWithResultingSportsbookGroupErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game Odds - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2018-11-20&lt;/code&gt;, &lt;code&gt;2018-11-23&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsPreGameOddsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full game odds (spread, moneyline, total) for games on a given date. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsPreGameOddsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/GameOddsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsPreGameOddsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Pre-Game Odds Line Movement
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of an NHL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;13096&lt;/code&gt; or &lt;code&gt;13110&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GameInfo3"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsPreGameOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the non-full-game odds (spread, moneyline, total) for games on a given date. Non-full-game means 1st-half or 1st-quarter, for example, rather than full game. Returns the full line movement for the given game. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<IReadOnlyList<GameInfo3>> NhlV3OddsPreGameOddsLineMovement(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/GameOddsLineMovement/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GameInfo3>>(),
            NhlV3OddsPreGameOddsLineMovementErrorResponse.Instance,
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
    /// <exception cref="SdkException{TResult}"> of <see cref="NhlV3OddsSportsbooksByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<IReadOnlyList<Sportsbook>> NhlV3OddsSportsbooksByActive(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nhl/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Sportsbook>>(),
            NhlV3OddsSportsbooksByActiveErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
