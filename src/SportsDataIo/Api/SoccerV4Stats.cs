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
using SportsDataIo.Requests.SoccerV4Stats;

namespace SportsDataIo.Api;

public sealed class SoccerV4Stats
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SoccerV4Stats(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsBoxScoreFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreSoccerApi>> SoccerV4StatsBoxScoreFinal(SoccerV4StatsBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/BoxScoreFinal/{competition}/{gameid}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("gameid", request.Gameid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> of <see cref="SoccerV4StatsBoxScoreFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoreFinalError>> SoccerV4StatsBoxScoreFinalAsResult(SoccerV4StatsBoxScoreFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/BoxScoreFinal/{competition}/{gameid}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("gameid", request.Gameid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoreFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsBoxScoreLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreSoccerApi>> SoccerV4StatsBoxScoreLiveFinal(SoccerV4StatsBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/BoxScore/{competition}/{gameid}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("gameid", request.Gameid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Score [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> of <see cref="SoccerV4StatsBoxScoreLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the game, called per individual game.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoreLiveFinalError>> SoccerV4StatsBoxScoreLiveFinalAsResult(SoccerV4StatsBoxScoreLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/BoxScore/{competition}/{gameid}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("gameid", request.Gameid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoreLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsBoxScoresByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreSoccerApi>> SoccerV4StatsBoxScoresByDateFinal(SoccerV4StatsBoxScoresByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/BoxScoresFinal/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoresByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> of <see cref="SoccerV4StatsBoxScoresByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified date for each game that took place, down to the team and player stat level, delivered after the game is complete.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoresByDateFinalError>> SoccerV4StatsBoxScoresByDateFinalAsResult(SoccerV4StatsBoxScoresByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/BoxScoresFinal/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoresByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsBoxScoresByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date within a competition.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreSoccerApi>> SoccerV4StatsBoxScoresByDateLiveFinal(SoccerV4StatsBoxScoresByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/BoxScoresByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoresByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> of <see cref="SoccerV4StatsBoxScoresByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Full statistical information for a specified game, down to the team and player stat level, delivered live during the games, called for all games on a given date within a competition.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoresByDateLiveFinalError>> SoccerV4StatsBoxScoresByDateLiveFinalAsResult(SoccerV4StatsBoxScoresByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/BoxScoresByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoresByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Delta - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsBoxScoresDeltaByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This method returns all box scores for a given date in a given competition, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<IReadOnlyList<BoxScoreSoccerApi>> SoccerV4StatsBoxScoresDeltaByDate(SoccerV4StatsBoxScoresDeltaByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/BoxScoresDeltaByDate/{competition}/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoresDeltaByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Box Scores Delta - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="BoxScoreSoccerApi"/> of <see cref="SoccerV4StatsBoxScoresDeltaByDateError"/> instance.</returns>
    /// <remarks>
    /// This method returns all box scores for a given date in a given competition, but only returns player stats that have changed in the last X minutes as specified in your API call. By definition this is a live endpoint, not final.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<BoxScoreSoccerApi>, SoccerV4StatsBoxScoresDeltaByDateError>> SoccerV4StatsBoxScoresDeltaByDateAsResult(SoccerV4StatsBoxScoresDeltaByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/BoxScoresDeltaByDate/{competition}/{date}/{minutes}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
                new TemplateParam("minutes", request.Minutes),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<BoxScoreSoccerApi>>(),
            SoccerV4StatsBoxScoresDeltaByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGameSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsFantasyPointsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A simple list of fantasy points awarded to players who took part in a given competition's games on a given date.
    /// </remarks>
    public Task<IReadOnlyList<FantasyGameSoccerApi>> SoccerV4StatsFantasyPointsByDate(SoccerV4StatsFantasyPointsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/FantasyGameStatsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGameSoccerApi>>(),
            SoccerV4StatsFantasyPointsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fantasy Points - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FantasyGameSoccerApi"/> of <see cref="SoccerV4StatsFantasyPointsByDateError"/> instance.</returns>
    /// <remarks>
    /// A simple list of fantasy points awarded to players who took part in a given competition's games on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FantasyGameSoccerApi>, SoccerV4StatsFantasyPointsByDateError>> SoccerV4StatsFantasyPointsByDateAsResult(SoccerV4StatsFantasyPointsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/FantasyGameStatsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FantasyGameSoccerApi>>(),
            SoccerV4StatsFantasyPointsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Lineups - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsLineupsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Projected and confirmed starting XIs and substitute benches for a given competition on a given date.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameBasic>> SoccerV4StatsLineupsByDate(SoccerV4StatsLineupsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/LineupsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameBasic>>(),
            SoccerV4StatsLineupsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Lineups - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameBasic"/> of <see cref="SoccerV4StatsLineupsByDateError"/> instance.</returns>
    /// <remarks>
    /// Projected and confirmed starting XIs and substitute benches for a given competition on a given date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameBasic>, SoccerV4StatsLineupsByDateError>> SoccerV4StatsLineupsByDateAsResult(SoccerV4StatsLineupsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/LineupsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameBasic>>(),
            SoccerV4StatsLineupsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsPlayerGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games for a given competition on a given date after each game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameSoccerApi>> SoccerV4StatsPlayerGameStatsByDateFinal(SoccerV4StatsPlayerGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/PlayerGameStatsByDateFinal/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameSoccerApi>>(),
            SoccerV4StatsPlayerGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameSoccerApi"/> of <see cref="SoccerV4StatsPlayerGameStatsByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games for a given competition on a given date after each game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameSoccerApi>, SoccerV4StatsPlayerGameStatsByDateFinalError>> SoccerV4StatsPlayerGameStatsByDateFinalAsResult(SoccerV4StatsPlayerGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/PlayerGameStatsByDateFinal/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameSoccerApi>>(),
            SoccerV4StatsPlayerGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsPlayerGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games on a given date in a given competition, both live and after each game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<PlayerGameSoccerApi>> SoccerV4StatsPlayerGameStatsByDateLiveFinal(SoccerV4StatsPlayerGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/PlayerGameStatsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameSoccerApi>>(),
            SoccerV4StatsPlayerGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerGameSoccerApi"/> of <see cref="SoccerV4StatsPlayerGameStatsByDateLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record for all involved players across all teams' games on a given date in a given competition, both live and after each game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<PlayerGameSoccerApi>, SoccerV4StatsPlayerGameStatsByDateLiveFinalError>> SoccerV4StatsPlayerGameStatsByDateLiveFinalAsResult(SoccerV4StatsPlayerGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/PlayerGameStatsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerGameSoccerApi>>(),
            SoccerV4StatsPlayerGameStatsByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Round"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsPlayerSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<IReadOnlyList<Round>> SoccerV4StatsPlayerSeasonStats(SoccerV4StatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/PlayerSeasonStats/{competition}/{season}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("season", request.Season),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Round>>(),
            SoccerV4StatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Round"/> of <see cref="SoccerV4StatsPlayerSeasonStatsError"/> instance.</returns>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all players for a given season.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Round>, SoccerV4StatsPlayerSeasonStatsError>> SoccerV4StatsPlayerSeasonStatsAsResult(SoccerV4StatsPlayerSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/PlayerSeasonStats/{competition}/{season}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("season", request.Season),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Round>>(),
            SoccerV4StatsPlayerSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameSoccerApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4StatsTeamGameStatsByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a games in a given competition on a given date, updated as each game has concluded.
    /// </remarks>
    public Task<IReadOnlyList<TeamGameSoccerApi>> SoccerV4StatsTeamGameStatsByDateFinal(SoccerV4StatsTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/stats/{format}/TeamGameStatsByDateFinal/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameSoccerApi>>(),
            SoccerV4StatsTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGameSoccerApi"/> of <see cref="SoccerV4StatsTeamGameStatsByDateFinalError"/> instance.</returns>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a games in a given competition on a given date, updated as each game has concluded.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<TeamGameSoccerApi>, SoccerV4StatsTeamGameStatsByDateFinalError>> SoccerV4StatsTeamGameStatsByDateFinalAsResult(SoccerV4StatsTeamGameStatsByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v4/soccer/stats/{format}/TeamGameStatsByDateFinal/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGameSoccerApi>>(),
            SoccerV4StatsTeamGameStatsByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
