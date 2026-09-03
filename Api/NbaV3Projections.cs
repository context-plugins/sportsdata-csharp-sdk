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

public sealed class NbaV3Projections
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NbaV3Projections(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// DFS Slates - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2017-DEC-01&lt;/code&gt;, &lt;code&gt;2018-FEB-15&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="DfsSlate"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NbaV3ProjectionsDfsSlatesByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns DFS Slates which have not yet started, with their player and salary information.
    /// </remarks>
    public Task<IReadOnlyList<DfsSlate>> NbaV3ProjectionsDfsSlatesByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nba/projections/{format}/DfsSlatesByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<DfsSlate>>(),
            NbaV3ProjectionsDfsSlatesByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Player Details - by Injured
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NbaV3ProjectionsPlayerDetailsByInjuredError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides all currently injured NBA players, along with injury details.
    /// </remarks>
    public Task<IReadOnlyList<Player1>> NbaV3ProjectionsPlayerDetailsByInjured(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nba/projections/{format}/InjuredPlayers"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player1>>(),
            NbaV3ProjectionsPlayerDetailsByInjuredErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Projected Player Game Stats - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt;Examples: &lt;code&gt;2015-JUL-31&lt;/code&gt;, &lt;code&gt;2015-SEP-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameProjection1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NbaV3ProjectionsProjectedPlayerGameStatsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections, including DFS salary information and injuries, for fantasy players, called by date.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameProjection1>> NbaV3ProjectionsProjectedPlayerGameStatsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nba/projections/{format}/PlayerGameProjectionStatsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameProjection1>>(),
            NbaV3ProjectionsProjectedPlayerGameStatsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Projected Player Season Stats
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjection1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NbaV3ProjectionsProjectedPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections for all active players for the season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonProjection1>> NbaV3ProjectionsProjectedPlayerSeasonStats(Format format,
        string season,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nba/projections/{format}/PlayerSeasonProjectionStats/{season}"),
            [new TemplateParam("format", format), new TemplateParam("season", season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjection1>>(),
            NbaV3ProjectionsProjectedPlayerSeasonStatsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Projected Player Season Stats - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season (with optional season type).&lt;br&gt;Examples: &lt;code&gt;2018&lt;/code&gt;, &lt;code&gt;2019&lt;/code&gt;, etc.</param>
    /// <param name="team">The abbreviation of the requested team. &lt;br&gt;Examples: &lt;code&gt;MIA&lt;/code&gt;, &lt;code&gt;PHI&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonProjection1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// SportsDataIO's proprietary projections for all active players for the season, called by team
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonProjection1>> NbaV3ProjectionsProjectedPlayerSeasonStatsByTeam(Format format,
        string season,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nba/projections/{format}/PlayerSeasonProjectionStatsByTeam/{season}/{team}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonProjection1>>(),
            NbaV3ProjectionsProjectedPlayerSeasonStatsByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Starting Lineups - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the game(s). &lt;br&gt; Examples: &lt;code&gt;2021-OCT-12&lt;/code&gt;, &lt;code&gt;2021-DEC-09&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="StartingLineups"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NbaV3ProjectionsStartingLineupsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint provides the projected &amp; confirmed starting lineups for NBA games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<StartingLineups>> NbaV3ProjectionsStartingLineupsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nba/projections/{format}/StartingLineupsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<StartingLineups>>(),
            NbaV3ProjectionsStartingLineupsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
