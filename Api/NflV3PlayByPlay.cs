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

public sealed class NflV3PlayByPlay
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NflV3PlayByPlay(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Play By Play - by Team [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season and the season type. If no season type is provided, then the default is regular season.           &lt;br&gt;Examples: &lt;code&gt;2015REG&lt;/code&gt;, &lt;code&gt;2015PRE&lt;/code&gt;, &lt;code&gt;2015POST&lt;/code&gt;.</param>
    /// <param name="week">Week of the season. Valid values are as follows: Preseason 0 to 4, Regular Season 1 to 17, Postseason 1 to 4.           Example: &lt;code&gt;1&lt;/code&gt;</param>
    /// <param name="hometeam">Abbreviation of the home team. Example: &lt;code&gt;WAS&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3PbpPlayByPlayByTeamFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by team.
    /// </remarks>
    public Task<PlayByPlay> NflV3PbpPlayByPlayByTeamFinal(Format format,
        string season,
        string week,
        string hometeam,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/pbp/{format}/PlayByPlayFinal/{season}/{week}/{hometeam}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week),
                new TemplateParam("hometeam", hometeam)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayByTeamFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Play By Play - by Team [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season and the season type. If no season type is provided, then the default is regular season.           &lt;br&gt;Examples: &lt;code&gt;2015REG&lt;/code&gt;, &lt;code&gt;2015PRE&lt;/code&gt;, &lt;code&gt;2015POST&lt;/code&gt;.</param>
    /// <param name="week">Week of the season. Valid values are as follows: Preseason 0 to 4, Regular Season 1 to 17, Postseason 1 to 4.           Example: &lt;code&gt;1&lt;/code&gt;</param>
    /// <param name="hometeam">Abbreviation of the home team. Example: &lt;code&gt;WAS&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3PbpPlayByPlayByTeamLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by team.
    /// </remarks>
    public Task<PlayByPlay> NflV3PbpPlayByPlayByTeamLiveFinal(Format format,
        string season,
        string week,
        string hometeam,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/pbp/{format}/PlayByPlay/{season}/{week}/{hometeam}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week),
                new TemplateParam("hometeam", hometeam)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayByTeamLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Play By Play [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of a NFL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt; or &lt;code&gt;16905&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3PbpPlayByPlayFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered final (after the game ends), called by team.
    /// </remarks>
    public Task<PlayByPlay> NflV3PbpPlayByPlayFinal(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/pbp/{format}/PlayByPlayFinal/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Play By Play [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="gameid">The GameID of a NFL game.  GameIDs can be found in the Games API.  Valid entries are &lt;code&gt;14620&lt;/code&gt; or &lt;code&gt;16905&lt;/code&gt;</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3PbpPlayByPlayLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Each invididual play, its type and outcome, complete with player and team stats down to the play level, delivered live in real-time, called by game.
    /// </remarks>
    public Task<PlayByPlay> NflV3PbpPlayByPlayLiveFinal(Format format,
        string gameid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/pbp/{format}/PlayByPlay/{gameid}"),
            [new TemplateParam("format", format), new TemplateParam("gameid", gameid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PlayByPlay>(),
            NflV3PbpPlayByPlayLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Play By Play Delta
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="season">Year of the season and the season type. If no season type is provided, then the default is regular season.           &lt;br&gt;Examples: &lt;code&gt;2015REG&lt;/code&gt;, &lt;code&gt;2015PRE&lt;/code&gt;, &lt;code&gt;2015POST&lt;/code&gt;.</param>
    /// <param name="week">Week of the season. Valid values are as follows: Preseason 0 to 4, Regular Season 1 to 17, Postseason 1 to 4.           Example: &lt;code&gt;1&lt;/code&gt;</param>
    /// <param name="minutes">Only returns player statistics that have changed in the last X minutes.  You specify how many minutes in time to go back.  Valid entries are:&lt;br&gt;           &lt;code&gt;1&lt;/code&gt; or &lt;code&gt;2&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3PbpPlayByPlayDeltaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all play-by-plays for a given season and week, but only returnsplays that have changed in the last X minutes as specified in your API call. by definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<PlayByPlay>> NflV3PbpPlayByPlayDelta(Format format,
        string season,
        string week,
        string minutes,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/pbp/{format}/PlayByPlayDelta/{season}/{week}/{minutes}"),
            [new TemplateParam("format", format),
                new TemplateParam("season", season),
                new TemplateParam("week", week),
                new TemplateParam("minutes", minutes)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlay>>(),
            NflV3PbpPlayByPlayDeltaErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Play By Play Simulation
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="numberofplays">The number of plays to progress in this NFL live game simulation. Example entries are &lt;code&gt;0&lt;/code&gt;, &lt;code&gt;1&lt;/code&gt;, &lt;code&gt;2&lt;/code&gt;, &lt;code&gt;3&lt;/code&gt;, &lt;code&gt;150&lt;/code&gt;, &lt;code&gt;200&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayByPlay"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3PbpPlayByPlaySimulationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets simulated live play-by-play of NFL games, covering the Conference Championship games on January 21, 2018.
    /// </remarks>
    public Task<IReadOnlyList<PlayByPlay>> NflV3PbpPlayByPlaySimulation(Format format,
        string numberofplays,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/pbp/{format}/SimulatedPlayByPlay/{numberofplays}"),
            [new TemplateParam("format", format), new TemplateParam("numberofplays", numberofplays)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayByPlay>>(),
            NflV3PbpPlayByPlaySimulationErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
