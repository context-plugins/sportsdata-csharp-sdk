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

public sealed class MmaV3Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MmaV3Scores(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Event
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="eventid">The unique ID of this event. &lt;br&gt; Examples: &lt;code&gt;51&lt;/code&gt;, &lt;code&gt;52&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventDetail"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3ScoresEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all fights that will take place within a given EventId (fight card.)
    /// </remarks>
    public Task<EventDetail> MmaV3ScoresEvent(Format format,
        string eventid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/scores/{format}/Event/{eventid}"),
            [new TemplateParam("format", format), new TemplateParam("eventid", eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventDetail>(),
            MmaV3ScoresEventErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fighter Profile - By Fighter
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="fighterid">Each fighter has a unique ID assigned by FantasyData. Fighter IDs can be determined by pulling player related data. Example: &lt;code&gt;140000098&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Fighter"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3ScoresFighterProfileByFighterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// An individual fighter profile.
    /// </remarks>
    public Task<Fighter> MmaV3ScoresFighterProfileByFighter(Format format,
        string fighterid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/scores/{format}/Fighter/{fighterid}"),
            [new TemplateParam("format", format), new TemplateParam("fighterid", fighterid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Fighter>(),
            MmaV3ScoresFighterProfileByFighterErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fighter Profiles - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Fighter"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3ScoresFighterProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all fighters with their basic biographical information and career records.
    /// </remarks>
    public Task<IReadOnlyList<Fighter>> MmaV3ScoresFighterProfilesAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/scores/{format}/Fighters"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Fighter>>(),
            MmaV3ScoresFighterProfilesAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fighter Profiles (Basic) - All
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FighterBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3ScoresFighterProfilesBasicAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A stripped-down list of all fighters with basic profile information, ideal for simple applications.
    /// </remarks>
    public Task<IReadOnlyList<FighterBasic>> MmaV3ScoresFighterProfilesBasicAll(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/scores/{format}/FightersBasic"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FighterBasic>>(),
            MmaV3ScoresFighterProfilesBasicAllErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Leagues
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="League"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3ScoresLeaguesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all leagues (currently this returns just UFC.)
    /// </remarks>
    public Task<IReadOnlyList<League>> MmaV3ScoresLeagues(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/scores/{format}/Leagues"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<League>>(),
            MmaV3ScoresLeaguesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="league">The name of the league.&lt;br&gt;Examples: &lt;code&gt;UFC&lt;/code&gt;, etc</param>
    /// <param name="season">Year of the season.&lt;br&gt;Examples: &lt;code&gt;2019&lt;/code&gt;, &lt;code&gt;2020&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Event"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all upcoming Events, from which the Fights can be discovered.
    /// </remarks>
    public Task<IReadOnlyList<Event>> MmaV3ScoresSchedules(Format format,
        string league,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/scores/{format}/Schedule/{league}/{season}"),
            [new TemplateParam("format", format),
                new TemplateParam("league", league),
                new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Event>>(),
            MmaV3ScoresSchedulesErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
