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
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The top level EventId for the event (i.e. UFC 250).  Distinct from the BettingEventId.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent6"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsBettingEventsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The list of current BettingEvents for the given fight event (i.e. card of fights), from which Betting Market data can be gathered via the Betting Markets by Event endpoint, for all available Betting Market types (e.g. Player Props, Team Props.)
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent6>> MmaV3OddsBettingEventsByEvent(Format format,
        string eventId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/BettingEventsByEvent/{eventId}"),
            [new TemplateParam("format", format), new TemplateParam("eventId", eventId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent6>>(),
            MmaV3OddsBettingEventsByEventErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Events - Upcoming
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingEvent6"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsBettingEventsUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all BettingEvents that are currently scheduled and that have associated FightIds.
    /// </remarks>
    public Task<IReadOnlyList<BettingEvent6>> MmaV3OddsBettingEventsUpcoming(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/UpcomingBettingEvents"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingEvent6>>(),
            MmaV3OddsBettingEventsUpcomingErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Fighter Props - by Event
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The top level EventId for the event (i.e. UFC 250).  Distinct from the BettingEventId.</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;  &lt;b&gt;Important Note:&lt;/b&gt; the default parameter of available is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;  Possible values include: &lt;br&gt;&lt;br&gt; &lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt; &lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsBettingFighterPropsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This works in the same way as Betting Markets by Market Type but is prefiltered to the Player (Fighter) Props type only. Ideal if your application will only ever require Player Props, but if you also want Fight Props etc. it is recommended to use the by Market Type endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket4>> MmaV3OddsBettingFighterPropsByEvent(Format format,
        string eventId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/BettingFighterPropsByEvent/{eventId}"),
            [new TemplateParam("format", format), new TemplateParam("eventId", eventId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket4>>(),
            MmaV3OddsBettingFighterPropsByEventErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Market
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="marketId">The BettingMarketId of the desired market for which to pull all outcomes/bets.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingMarket4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsBettingMarketError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns full line movement for a given BettingMarket. Due to the sheer size of the output and the level of detail, it is intended for historical data purposes and not for the most up-to-the-second lines.
    /// </remarks>
    public Task<BettingMarket4> MmaV3OddsBettingMarket(Format format,
        string marketId,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/BettingMarket/{marketId}"),
            [new TemplateParam("format", format), new TemplateParam("marketId", marketId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingMarket4>(),
            MmaV3OddsBettingMarketErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Event
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="bettingEventId">The BettingEventId for which to pull all betting markets (includes outcomes/bets).</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsBettingMarketsByEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the markets of all available types (e.g. Player Props, Fight Props) and available outcomes for a given BettingEventID.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket4>> MmaV3OddsBettingMarketsByEvent(Format format,
        string bettingEventId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/BettingMarketsByBettingEvent/{bettingEventId}"),
            [new TemplateParam("format", format), new TemplateParam("bettingEventId", bettingEventId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket4>>(),
            MmaV3OddsBettingMarketsByEventErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Markets - by Market Type
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventId">The top level EventId for the event (i.e. UFC 250).  Distinct from the BettingEventId.</param>
    /// <param name="marketTypeId">The BettingMarketTypeId of the desired market types to pull. See BettingMetaData endpoint for all of the types.</param>
    /// <param name="include">This parameter indicates which &lt;code&gt;BettingOutcome&lt;/code&gt; records to return in the payload. By default, this endpoint only returns available outcomes, excluding the unlisted bets. &lt;br&gt;&lt;br&gt;&lt;b&gt;Important Note:&lt;/b&gt; the default parameter of &lt;code&gt;available&lt;/code&gt; is much faster and provides the best performance. Passing unlisted will return unlisted odds, but these are cached for much longer and may be several minutes old. For best performance, the default parameter is highly recommended. &lt;br&gt;&lt;br&gt;Possible values include: &lt;br&gt;&lt;br&gt;&lt;code&gt;available&lt;/code&gt; - excludes any betting outcomes that have been removed/unlisted by the respective sportsbook. This is more lightweight and delivers odds much faster than using unlisted. &lt;br&gt;&lt;br&gt;&lt;code&gt;unlisted&lt;/code&gt; - includes the most recently available betting outcome per sportsbook, for each listed market, even those outcomes are expired/unlisted or otherwise unavailable from the respective sportsbook. This is a far heavier payload, and it's cached for much longer than available. &lt;br&gt;&lt;br&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BettingMarket4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsBettingMarketsByMarketTypeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns Markets and available outcomes for a given event and market type requested. A lighter call than by BettingEventID as it only includes markets tagged with the specific MarketType, a full list of which is available for each sport in its Betting Metadata endpoint.
    /// </remarks>
    public Task<IReadOnlyList<BettingMarket4>> MmaV3OddsBettingMarketsByMarketType(Format format,
        string eventId,
        string marketTypeId,
        Include? include,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/BettingMarketsByMarketType/{eventId}/{marketTypeId}"),
            [new TemplateParam("format", format),
                new TemplateParam("eventId", eventId),
                new TemplateParam("marketTypeId", marketTypeId)],
            [new Param("include", include)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BettingMarket4>>(),
            MmaV3OddsBettingMarketsByMarketTypeErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Betting Metadata
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BettingEntityMetadataCollection4"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsBettingMetadataError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the list of MarketTypes, BetTypes, PeriodTypes, OutcomeTypes, and ResultTypes to map the IDs to descriptive names. Also includes a list of the MarketType, BetType &amp; PeriodType combinations which we will have resulting for.
    /// </remarks>
    public Task<BettingEntityMetadataCollection4> MmaV3OddsBettingMetadata(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/BettingMetadata"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BettingEntityMetadataCollection4>(),
            MmaV3OddsBettingMetadataErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Event Fight Odds
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventid">The unique ID of this event. &lt;br&gt; Examples: &lt;code&gt;51&lt;/code&gt;, &lt;code&gt;52&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventOdds"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsEventFightOddsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns basic fight odds (e.g. moneyline) for all fights in a given event. Only returns the most recently seen odds, not inclusive of line movement.
    /// </remarks>
    public Task<EventOdds> MmaV3OddsEventFightOdds(Format format,
        string eventid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/EventOdds/{eventid}"),
            [new TemplateParam("format", format), new TemplateParam("eventid", eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventOdds>(),
            MmaV3OddsEventFightOddsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Event Fight Odds Line Movement
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventid">The unique ID of this event. &lt;br&gt; Examples: &lt;code&gt;51&lt;/code&gt;, &lt;code&gt;52&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventOdds"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsEventFightOddsLineMovementError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns basic fight odds (e.g. moneyline) for all fights in a given event. Returns the full line movement for the fights. This endpoint has a longer cache as it is meant for historical data/line movement rather than the most up to the second line.
    /// </remarks>
    public Task<EventOdds> MmaV3OddsEventFightOddsLineMovement(Format format,
        string eventid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/EventOddsLineMovement/{eventid}"),
            [new TemplateParam("format", format), new TemplateParam("eventid", eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventOdds>(),
            MmaV3OddsEventFightOddsLineMovementErrorResponse.Instance,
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
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3OddsSportsbooksByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all available sportsbooks with their associated unique IDs.
    /// </remarks>
    public Task<IReadOnlyList<Sportsbook>> MmaV3OddsSportsbooksByActive(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/odds/{format}/ActiveSportsbooks"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Sportsbook>>(),
            MmaV3OddsSportsbooksByActiveErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
