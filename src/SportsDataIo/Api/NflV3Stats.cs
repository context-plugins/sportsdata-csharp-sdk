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
using SportsDataIo.Requests.NflV3Stats;

namespace SportsDataIo.Api;

public sealed class NflV3Stats
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NflV3Stats(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Box Score - by Team [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScoreV3"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsBoxScoreByTeamFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a given team's game in a specified season and week, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<BoxScoreV3> NflV3StatsBoxScoreByTeamFinal(NflV3StatsBoxScoreByTeamFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/BoxScoreByTeamFinal/{season}/{week}/{hometeam}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("hometeam", request.Hometeam),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreV3>(),
            NflV3StatsBoxScoreByTeamFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score - by Team [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScoreV3"/> of <see cref="NflV3StatsBoxScoreByTeamFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a given team's game in a specified season and week, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<BoxScoreV3, NflV3StatsBoxScoreByTeamFinalError>> NflV3StatsBoxScoreByTeamFinalAsResult(NflV3StatsBoxScoreByTeamFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/BoxScoreByTeamFinal/{season}/{week}/{hometeam}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("hometeam", request.Hometeam),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreV3>(),
            NflV3StatsBoxScoreByTeamFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score - by Team [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScoreV3"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsBoxScoreByTeamLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called for a given team's game in a given week and season.
    /// </remarks>
    public Task<BoxScoreV3> NflV3StatsBoxScoreByTeamLiveFinal(NflV3StatsBoxScoreByTeamLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/BoxScoreV3/{season}/{week}/{hometeam}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("hometeam", request.Hometeam),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreV3>(),
            NflV3StatsBoxScoreByTeamLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score - by Team [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScoreV3"/> of <see cref="NflV3StatsBoxScoreByTeamLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called for a given team's game in a given week and season.
    /// </remarks>
    public Task<ApiResult<BoxScoreV3, NflV3StatsBoxScoreByTeamLiveFinalError>> NflV3StatsBoxScoreByTeamLiveFinalAsResult(NflV3StatsBoxScoreByTeamLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/BoxScoreV3/{season}/{week}/{hometeam}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("hometeam", request.Hometeam),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreV3>(),
            NflV3StatsBoxScoreByTeamLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScoreV3"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsBoxScoreFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<BoxScoreV3> NflV3StatsBoxScoreFinal(NflV3StatsBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/BoxScoreFinal/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreV3>(),
            NflV3StatsBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScoreV3"/> of <see cref="NflV3StatsBoxScoreFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<BoxScoreV3, NflV3StatsBoxScoreFinalError>> NflV3StatsBoxScoreFinalAsResult(NflV3StatsBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/BoxScoreFinal/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreV3>(),
            NflV3StatsBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="BoxScoreV3"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsBoxScoreLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<BoxScoreV3> NflV3StatsBoxScoreLiveFinal(NflV3StatsBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/BoxScoreByScoreIDV3/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreV3>(),
            NflV3StatsBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="BoxScoreV3"/> of <see cref="NflV3StatsBoxScoreLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<ApiResult<BoxScoreV3, NflV3StatsBoxScoreLiveFinalError>> NflV3StatsBoxScoreLiveFinalAsResult(NflV3StatsBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/BoxScoreByScoreIDV3/{scoreid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("scoreid", request.Scoreid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<BoxScoreV3>(),
            NflV3StatsBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Week [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreV3"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsBoxScoresByWeekFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game week for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreV3>> NflV3StatsBoxScoresByWeekFinal(NflV3StatsBoxScoresByWeekFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/BoxScoresFinal/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreV3>>(),
            NflV3StatsBoxScoresByWeekFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Week [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreV3"/> of <see cref="NflV3StatsBoxScoresByWeekFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game week for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreV3>, NflV3StatsBoxScoresByWeekFinalError>> NflV3StatsBoxScoresByWeekFinalAsResult(NflV3StatsBoxScoresByWeekFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/BoxScoresFinal/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreV3>>(),
            NflV3StatsBoxScoresByWeekFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Delta - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreV3"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsBoxScoresDeltaByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all box scores for a given season and week, but only returns player stats that have changed in the last X minutes as specified in your API call. You can also filter by type of player stats to include, such as traditional fantasy players, IDP players or all players. by definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreV3>> NflV3StatsBoxScoresDeltaByWeek(NflV3StatsBoxScoresDeltaByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/BoxScoresDeltaV3/{season}/{week}/{playerstoinclude}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("playerstoinclude", request.Playerstoinclude),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreV3>>(),
            NflV3StatsBoxScoresDeltaByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Delta - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreV3"/> of <see cref="NflV3StatsBoxScoresDeltaByWeekError"/> instance.</returns>
    /// <remarks>
    /// This method returns all box scores for a given season and week, but only returns player stats that have changed in the last X minutes as specified in your API call. You can also filter by type of player stats to include, such as traditional fantasy players, IDP players or all players. by definition this is a live endpoint, not final.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreV3>, NflV3StatsBoxScoresDeltaByWeekError>> NflV3StatsBoxScoresDeltaByWeekAsResult(NflV3StatsBoxScoresDeltaByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/BoxScoresDeltaV3/{season}/{week}/{playerstoinclude}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("playerstoinclude", request.Playerstoinclude),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreV3>>(),
            NflV3StatsBoxScoresDeltaByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreV3"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsBoxScoresSimulationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets simulated live box scores of NFL games, covering the Conference Championship games on January 21, 2018.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreV3>> NflV3StatsBoxScoresSimulation(NflV3StatsBoxScoresSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/SimulatedBoxScoresV3/{numberofplays}"),
            [new TemplateParam("format", request.Format), new TemplateParam("numberofplays", request.Numberofplays)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreV3>>(),
            NflV3StatsBoxScoresSimulationError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreV3"/> of <see cref="NflV3StatsBoxScoresSimulationError"/> instance.</returns>
    /// <remarks>
    /// Gets simulated live box scores of NFL games, covering the Conference Championship games on January 21, 2018.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreV3>, NflV3StatsBoxScoresSimulationError>> NflV3StatsBoxScoresSimulationAsResult(NflV3StatsBoxScoresSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/SimulatedBoxScoresV3/{numberofplays}"),
            [new TemplateParam("format", request.Format), new TemplateParam("numberofplays", request.Numberofplays)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreV3>>(),
            NflV3StatsBoxScoresSimulationError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Defense Game Stats - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyDefenseGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsFantasyDefenseGameStatsAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns stats and fantasy points for a given game for the fantasy defense team (not IDP.)
    /// </remarks>
    public Task<IReadOnlyList<FantasyDefenseGame>> NflV3StatsFantasyDefenseGameStatsAll(NflV3StatsFantasyDefenseGameStatsAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/FantasyDefenseByGame/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyDefenseGame>>(),
            NflV3StatsFantasyDefenseGameStatsAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Defense Game Stats - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyDefenseGame"/> of <see cref="NflV3StatsFantasyDefenseGameStatsAllError"/> instance.</returns>
    /// <remarks>
    /// Returns stats and fantasy points for a given game for the fantasy defense team (not IDP.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FantasyDefenseGame>, NflV3StatsFantasyDefenseGameStatsAllError>> NflV3StatsFantasyDefenseGameStatsAllAsResult(NflV3StatsFantasyDefenseGameStatsAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/FantasyDefenseByGame/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyDefenseGame>>(),
            NflV3StatsFantasyDefenseGameStatsAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Defense Game Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FantasyDefenseGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsFantasyDefenseGameStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns stats and fantasy points for a given team's game for the fantasy defense team (not IDP.)
    /// </remarks>
    public Task<FantasyDefenseGame> NflV3StatsFantasyDefenseGameStatsByTeam(NflV3StatsFantasyDefenseGameStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/FantasyDefenseByGameByTeam/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyDefenseGame>(),
            NflV3StatsFantasyDefenseGameStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Defense Game Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FantasyDefenseGame"/> of <see cref="NflV3StatsFantasyDefenseGameStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Returns stats and fantasy points for a given team's game for the fantasy defense team (not IDP.)
    /// </remarks>
    public Task<ApiResult<FantasyDefenseGame, NflV3StatsFantasyDefenseGameStatsByTeamError>> NflV3StatsFantasyDefenseGameStatsByTeamAsResult(NflV3StatsFantasyDefenseGameStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/FantasyDefenseByGameByTeam/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyDefenseGame>(),
            NflV3StatsFantasyDefenseGameStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Defense Season Stats - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyDefenseSeason"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsFantasyDefenseSeasonStatsAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns stats and fantasy points for a given season for the fantasy defense team (not IDP.)
    /// </remarks>
    public Task<IReadOnlyList<FantasyDefenseSeason>> NflV3StatsFantasyDefenseSeasonStatsAll(NflV3StatsFantasyDefenseSeasonStatsAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/FantasyDefenseBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyDefenseSeason>>(),
            NflV3StatsFantasyDefenseSeasonStatsAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Defense Season Stats - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyDefenseSeason"/> of <see cref="NflV3StatsFantasyDefenseSeasonStatsAllError"/> instance.</returns>
    /// <remarks>
    /// Returns stats and fantasy points for a given season for the fantasy defense team (not IDP.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FantasyDefenseSeason>, NflV3StatsFantasyDefenseSeasonStatsAllError>> NflV3StatsFantasyDefenseSeasonStatsAllAsResult(NflV3StatsFantasyDefenseSeasonStatsAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/FantasyDefenseBySeason/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyDefenseSeason>>(),
            NflV3StatsFantasyDefenseSeasonStatsAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Defense Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FantasyDefenseSeason"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsFantasyDefenseSeasonStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns stats and fantasy points for a given team and season for the fantasy defense team (not IDP.)
    /// </remarks>
    public Task<FantasyDefenseSeason> NflV3StatsFantasyDefenseSeasonStatsByTeam(NflV3StatsFantasyDefenseSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/FantasyDefenseBySeasonByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyDefenseSeason>(),
            NflV3StatsFantasyDefenseSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Defense Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FantasyDefenseSeason"/> of <see cref="NflV3StatsFantasyDefenseSeasonStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Returns stats and fantasy points for a given team and season for the fantasy defense team (not IDP.)
    /// </remarks>
    public Task<ApiResult<FantasyDefenseSeason, NflV3StatsFantasyDefenseSeasonStatsByTeamError>> NflV3StatsFantasyDefenseSeasonStatsByTeamAsResult(NflV3StatsFantasyDefenseSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/FantasyDefenseBySeasonByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FantasyDefenseSeason>(),
            NflV3StatsFantasyDefenseSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Player Ownership Percentages (Season-Long) - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerOwnership"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Projected fantasy ownership of all players for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerOwnership>> NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeek(NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerOwnership/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerOwnership>>(),
            NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Player Ownership Percentages (Season-Long) - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerOwnership"/> of <see cref="NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError"/> instance.</returns>
    /// <remarks>
    /// Projected fantasy ownership of all players for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerOwnership>, NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError>> NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekAsResult(NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerOwnership/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerOwnership>>(),
            NflV3StatsFantasyPlayerOwnershipPercentagesSeasonLongByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsFantasyPointsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns a simple list of fantasy points and stats for each player for a given week.
    /// </remarks>
    public Task<IReadOnlyList<FantasyGame>> NflV3StatsFantasyPointsByWeek(NflV3StatsFantasyPointsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/FantasyGameStatsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGame>>(),
            NflV3StatsFantasyPointsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGame"/> of <see cref="NflV3StatsFantasyPointsByWeekError"/> instance.</returns>
    /// <remarks>
    /// Returns a simple list of fantasy points and stats for each player for a given week.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FantasyGame>, NflV3StatsFantasyPointsByWeekError>> NflV3StatsFantasyPointsByWeekAsResult(NflV3StatsFantasyPointsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/FantasyGameStatsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGame>>(),
            NflV3StatsFantasyPointsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Season [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Score"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsGamesBySeasonFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the quarter scores and full-time score.
    /// </remarks>
    public Task<IReadOnlyList<Score>> NflV3StatsGamesBySeasonFinal(NflV3StatsGamesBySeasonFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/ScoresFinal/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Score>>(),
            NflV3StatsGamesBySeasonFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Season [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Score"/> of <see cref="NflV3StatsGamesBySeasonFinalError"/> instance.</returns>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the quarter scores and full-time score.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Score>, NflV3StatsGamesBySeasonFinalError>> NflV3StatsGamesBySeasonFinalAsResult(NflV3StatsGamesBySeasonFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/ScoresFinal/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Score>>(),
            NflV3StatsGamesBySeasonFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Injuries - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Injury"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsInjuriesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all injured players and a description of their injuries.
    /// </remarks>
    public Task<IReadOnlyList<Injury>> NflV3StatsInjuriesAll(NflV3StatsInjuriesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/Injuries/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Injury>>(),
            NflV3StatsInjuriesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Injuries - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Injury"/> of <see cref="NflV3StatsInjuriesAllError"/> instance.</returns>
    /// <remarks>
    /// A list of all injured players and a description of their injuries.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Injury>, NflV3StatsInjuriesAllError>> NflV3StatsInjuriesAllAsResult(NflV3StatsInjuriesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/Injuries/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Injury>>(),
            NflV3StatsInjuriesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Injuries - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Injury"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsInjuriesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all injured players on a specified team and a description of their injuries.
    /// </remarks>
    public Task<IReadOnlyList<Injury>> NflV3StatsInjuriesByTeam(NflV3StatsInjuriesByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/Injuries/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Injury>>(),
            NflV3StatsInjuriesByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Injuries - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Injury"/> of <see cref="NflV3StatsInjuriesByTeamError"/> instance.</returns>
    /// <remarks>
    /// A list of all injured players on a specified team and a description of their injuries.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Injury>, NflV3StatsInjuriesByTeamError>> NflV3StatsInjuriesByTeamAsResult(NflV3StatsInjuriesByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/Injuries/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Injury>>(),
            NflV3StatsInjuriesByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Specify a season, a player, and number of games (either an integer or &lt;code&gt;all&lt;/code&gt;) to see all of their box score logs. Refreshed after their most recent game is complete.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame>> NflV3StatsPlayerGameLogsBySeason(NflV3StatsPlayerGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsBySeason/{season}/{playerid}/{numberofgames}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("playerid", request.Playerid),
                new TemplateParam("numberofgames", request.Numberofgames),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> of <see cref="NflV3StatsPlayerGameLogsBySeasonError"/> instance.</returns>
    /// <remarks>
    /// Specify a season, a player, and number of games (either an integer or &lt;code&gt;all&lt;/code&gt;) to see all of their box score logs. Refreshed after their most recent game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameLogsBySeasonError>> NflV3StatsPlayerGameLogsBySeasonAsResult(NflV3StatsPlayerGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsBySeason/{season}/{playerid}/{numberofgames}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("playerid", request.Playerid),
                new TemplateParam("numberofgames", request.Numberofgames),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Red Zone Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameRedZone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameRedZoneStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delivers all offensive stats within the red zone (within the 20-yard line of the defensive team) for all players in a given season or week.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameRedZone>> NflV3StatsPlayerGameRedZoneStats(NflV3StatsPlayerGameRedZoneStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameRedZoneStats/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameRedZone>>(),
            NflV3StatsPlayerGameRedZoneStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Red Zone Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameRedZone"/> of <see cref="NflV3StatsPlayerGameRedZoneStatsError"/> instance.</returns>
    /// <remarks>
    /// Delivers all offensive stats within the red zone (within the 20-yard line of the defensive team) for all players in a given season or week.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameRedZone>, NflV3StatsPlayerGameRedZoneStatsError>> NflV3StatsPlayerGameRedZoneStatsAsResult(NflV3StatsPlayerGameRedZoneStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameRedZoneStats/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameRedZone>>(),
            NflV3StatsPlayerGameRedZoneStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Red Zone Stats (Inside Five)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameRedZone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameRedZoneStatsInsideFiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delivers all offensive stats within the 5-yard line of the defensive team for all players in a given season or week.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameRedZone>> NflV3StatsPlayerGameRedZoneStatsInsideFive(NflV3StatsPlayerGameRedZoneStatsInsideFiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameRedZoneInsideFiveStats/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameRedZone>>(),
            NflV3StatsPlayerGameRedZoneStatsInsideFiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Red Zone Stats (Inside Five)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameRedZone"/> of <see cref="NflV3StatsPlayerGameRedZoneStatsInsideFiveError"/> instance.</returns>
    /// <remarks>
    /// Delivers all offensive stats within the 5-yard line of the defensive team for all players in a given season or week.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameRedZone>, NflV3StatsPlayerGameRedZoneStatsInsideFiveError>> NflV3StatsPlayerGameRedZoneStatsInsideFiveAsResult(NflV3StatsPlayerGameRedZoneStatsInsideFiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameRedZoneInsideFiveStats/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameRedZone>>(),
            NflV3StatsPlayerGameRedZoneStatsInsideFiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Red Zone Stats (Inside Ten)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameRedZone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameRedZoneStatsInsideTenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delivers all offensive stats within the 10-yard line of the defensive team for all players in a given season or week.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameRedZone>> NflV3StatsPlayerGameRedZoneStatsInsideTen(NflV3StatsPlayerGameRedZoneStatsInsideTenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameRedZoneInsideTenStats/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameRedZone>>(),
            NflV3StatsPlayerGameRedZoneStatsInsideTenError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Red Zone Stats (Inside Ten)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameRedZone"/> of <see cref="NflV3StatsPlayerGameRedZoneStatsInsideTenError"/> instance.</returns>
    /// <remarks>
    /// Delivers all offensive stats within the 10-yard line of the defensive team for all players in a given season or week.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameRedZone>, NflV3StatsPlayerGameRedZoneStatsInsideTenError>> NflV3StatsPlayerGameRedZoneStatsInsideTenAsResult(NflV3StatsPlayerGameRedZoneStatsInsideTenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameRedZoneInsideTenStats/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameRedZone>>(),
            NflV3StatsPlayerGameRedZoneStatsInsideTenError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Team [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameStatsByTeamFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players in a given team's game in a given week after the game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame>> NflV3StatsPlayerGameStatsByTeamFinal(NflV3StatsPlayerGameStatsByTeamFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByTeamFinal/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsByTeamFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Team [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> of <see cref="NflV3StatsPlayerGameStatsByTeamFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players in a given team's game in a given week after the game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsByTeamFinalError>> NflV3StatsPlayerGameStatsByTeamFinalAsResult(NflV3StatsPlayerGameStatsByTeamFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByTeamFinal/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsByTeamFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Team [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameStatsByTeamLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given team's game in a given week, updated live as the game takes place.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame>> NflV3StatsPlayerGameStatsByTeamLiveFinal(NflV3StatsPlayerGameStatsByTeamLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByTeam/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsByTeamLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Team [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> of <see cref="NflV3StatsPlayerGameStatsByTeamLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given team's game in a given week, updated live as the game takes place.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsByTeamLiveFinalError>> NflV3StatsPlayerGameStatsByTeamLiveFinalAsResult(NflV3StatsPlayerGameStatsByTeamLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByTeam/{season}/{week}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsByTeamLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Week [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameStatsByWeekFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games in a given week after the game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame>> NflV3StatsPlayerGameStatsByWeekFinal(NflV3StatsPlayerGameStatsByWeekFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByWeekFinal/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsByWeekFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Week [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> of <see cref="NflV3StatsPlayerGameStatsByWeekFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games in a given week after the game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsByWeekFinalError>> NflV3StatsPlayerGameStatsByWeekFinalAsResult(NflV3StatsPlayerGameStatsByWeekFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByWeekFinal/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsByWeekFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Week [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameStatsByWeekLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given week, updated live as the game takes place.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame>> NflV3StatsPlayerGameStatsByWeekLiveFinal(NflV3StatsPlayerGameStatsByWeekLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsByWeekLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Week [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> of <see cref="NflV3StatsPlayerGameStatsByWeekLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across a given week, updated live as the game takes place.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsByWeekLiveFinalError>> NflV3StatsPlayerGameStatsByWeekLiveFinalAsResult(NflV3StatsPlayerGameStatsByWeekLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsByWeekLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameStatsDeltaError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all player game stats, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame>> NflV3StatsPlayerGameStatsDelta(NflV3StatsPlayerGameStatsDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsDelta/{minutes}"),
            [new TemplateParam("format", request.Format), new TemplateParam("minutes", request.Minutes)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsDeltaError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats Delta
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> of <see cref="NflV3StatsPlayerGameStatsDeltaError"/> instance.</returns>
    /// <remarks>
    /// This method returns all player game stats, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsDeltaError>> NflV3StatsPlayerGameStatsDeltaAsResult(NflV3StatsPlayerGameStatsDeltaRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsDelta/{minutes}"),
            [new TemplateParam("format", request.Format), new TemplateParam("minutes", request.Minutes)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsDeltaError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats Delta - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerGameStatsDeltaByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all player scores for a given season and week, but only returns player stats that have changed in the last X minutes as specified in your API call. Ideal for live applications.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGame>> NflV3StatsPlayerGameStatsDeltaByWeek(NflV3StatsPlayerGameStatsDeltaByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByWeekDelta/{season}/{week}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsDeltaByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats Delta - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGame"/> of <see cref="NflV3StatsPlayerGameStatsDeltaByWeekError"/> instance.</returns>
    /// <remarks>
    /// This method returns all player scores for a given season and week, but only returns player stats that have changed in the last X minutes as specified in your API call. Ideal for live applications.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGame>, NflV3StatsPlayerGameStatsDeltaByWeekError>> NflV3StatsPlayerGameStatsDeltaByWeekAsResult(NflV3StatsPlayerGameStatsDeltaByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerGameStatsByWeekDelta/{season}/{week}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGame>>(),
            NflV3StatsPlayerGameStatsDeltaByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Red Zone Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonRedZone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerSeasonRedZoneStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delivers all offensive stats within the red zone (within the 20-yard line of the defensive team) for all players in a given season (i.e. the season total, not each individual game record.)
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonRedZone>> NflV3StatsPlayerSeasonRedZoneStats(NflV3StatsPlayerSeasonRedZoneStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonRedZoneStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonRedZone>>(),
            NflV3StatsPlayerSeasonRedZoneStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Red Zone Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonRedZone"/> of <see cref="NflV3StatsPlayerSeasonRedZoneStatsError"/> instance.</returns>
    /// <remarks>
    /// Delivers all offensive stats within the red zone (within the 20-yard line of the defensive team) for all players in a given season (i.e. the season total, not each individual game record.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonRedZone>, NflV3StatsPlayerSeasonRedZoneStatsError>> NflV3StatsPlayerSeasonRedZoneStatsAsResult(NflV3StatsPlayerSeasonRedZoneStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonRedZoneStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonRedZone>>(),
            NflV3StatsPlayerSeasonRedZoneStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Red Zone Stats (Inside Five)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonRedZone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delivers all offensive stats within the 5-yard line of the defensive team for all players in a given season (i.e. the season total, not each individual game record.)
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonRedZone>> NflV3StatsPlayerSeasonRedZoneStatsInsideFive(NflV3StatsPlayerSeasonRedZoneStatsInsideFiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonRedZoneInsideFiveStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonRedZone>>(),
            NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Red Zone Stats (Inside Five)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonRedZone"/> of <see cref="NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError"/> instance.</returns>
    /// <remarks>
    /// Delivers all offensive stats within the 5-yard line of the defensive team for all players in a given season (i.e. the season total, not each individual game record.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonRedZone>, NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError>> NflV3StatsPlayerSeasonRedZoneStatsInsideFiveAsResult(NflV3StatsPlayerSeasonRedZoneStatsInsideFiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonRedZoneInsideFiveStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonRedZone>>(),
            NflV3StatsPlayerSeasonRedZoneStatsInsideFiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Red Zone Stats (Inside Ten)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonRedZone"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerSeasonRedZoneStatsInsideTenError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delivers all offensive stats within the 10-yard line of the defensive team for all players in a given season (i.e. the season total, not each individual game record.)
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonRedZone>> NflV3StatsPlayerSeasonRedZoneStatsInsideTen(NflV3StatsPlayerSeasonRedZoneStatsInsideTenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonRedZoneInsideTenStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonRedZone>>(),
            NflV3StatsPlayerSeasonRedZoneStatsInsideTenError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Red Zone Stats (Inside Ten)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonRedZone"/> of <see cref="NflV3StatsPlayerSeasonRedZoneStatsInsideTenError"/> instance.</returns>
    /// <remarks>
    /// Delivers all offensive stats within the 10-yard line of the defensive team for all players in a given season (i.e. the season total, not each individual game record.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonRedZone>, NflV3StatsPlayerSeasonRedZoneStatsInsideTenError>> NflV3StatsPlayerSeasonRedZoneStatsInsideTenAsResult(NflV3StatsPlayerSeasonRedZoneStatsInsideTenRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonRedZoneInsideTenStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonRedZone>>(),
            NflV3StatsPlayerSeasonRedZoneStatsInsideTenError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeason>> NflV3StatsPlayerSeasonStats(NflV3StatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason>>(),
            NflV3StatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason"/> of <see cref="NflV3StatsPlayerSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeason>, NflV3StatsPlayerSeasonStatsError>> NflV3StatsPlayerSeasonStatsAsResult(NflV3StatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason>>(),
            NflV3StatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerSeasonStatsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for a given team's players in a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeason>> NflV3StatsPlayerSeasonStatsByTeam(NflV3StatsPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason>>(),
            NflV3StatsPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeason"/> of <see cref="NflV3StatsPlayerSeasonStatsByTeamError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for a given team's players in a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeason>, NflV3StatsPlayerSeasonStatsByTeamError>> NflV3StatsPlayerSeasonStatsByTeamAsResult(NflV3StatsPlayerSeasonStatsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonStatsByTeam/{season}/{team}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("team", request.Team),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeason>>(),
            NflV3StatsPlayerSeasonStatsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Third Down Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonThirdDown"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsPlayerSeasonThirdDownStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players on the third down for a given season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerSeasonThirdDown>> NflV3StatsPlayerSeasonThirdDownStats(NflV3StatsPlayerSeasonThirdDownStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonThirdDownStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonThirdDown>>(),
            NflV3StatsPlayerSeasonThirdDownStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Third Down Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerSeasonThirdDown"/> of <see cref="NflV3StatsPlayerSeasonThirdDownStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players on the third down for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerSeasonThirdDown>, NflV3StatsPlayerSeasonThirdDownStatsError>> NflV3StatsPlayerSeasonThirdDownStatsAsResult(NflV3StatsPlayerSeasonThirdDownStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/PlayerSeasonThirdDownStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerSeasonThirdDown>>(),
            NflV3StatsPlayerSeasonThirdDownStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pro Bowlers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerInfo"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsProBowlersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of players involved in the Pro Bowl, by season.
    /// </remarks>
    public Task<IReadOnlyList<PlayerInfo>> NflV3StatsProBowlers(NflV3StatsProBowlersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/ProBowlers/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerInfo>>(),
            NflV3StatsProBowlersError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Pro Bowlers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerInfo"/> of <see cref="NflV3StatsProBowlersError"/> instance.</returns>
    /// <remarks>
    /// A list of players involved in the Pro Bowl, by season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerInfo>, NflV3StatsProBowlersError>> NflV3StatsProBowlersAsResult(NflV3StatsProBowlersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/ProBowlers/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerInfo>>(),
            NflV3StatsProBowlersError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Game [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3StatsTeamGameStatsByGameFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a given team's game in a given week after the game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame>> NflV3StatsTeamGameStatsByGameFinal(NflV3StatsTeamGameStatsByGameFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/stats/{format}/TeamGameStatsFinal/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame>>(),
            NflV3StatsTeamGameStatsByGameFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Game [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame"/> of <see cref="NflV3StatsTeamGameStatsByGameFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a given team's game in a given week after the game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGame>, NflV3StatsTeamGameStatsByGameFinalError>> NflV3StatsTeamGameStatsByGameFinalAsResult(NflV3StatsTeamGameStatsByGameFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/stats/{format}/TeamGameStatsFinal/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame>>(),
            NflV3StatsTeamGameStatsByGameFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
