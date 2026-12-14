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
using SportsDataIo.Requests.NflV3Scores;

namespace SportsDataIo.Api;

public sealed class NflV3Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NflV3Scores(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresAreGamesInProgressError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns &lt;code&gt;true&lt;/code&gt; if there is at least one game being played at the time of the request or &lt;code&gt;false&lt;/code&gt; if there are none.
    /// </remarks>
    public Task<bool> NflV3ScoresAreGamesInProgress(NflV3ScoresAreGamesInProgressRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/AreAnyGamesInProgress"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<bool>(),
            NflV3ScoresAreGamesInProgressError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Bye Weeks
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Bye"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresByeWeeksError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get bye weeks for the teams during a specified NFL season.
    /// </remarks>
    public Task<IReadOnlyList<Bye>> NflV3ScoresByeWeeks(NflV3ScoresByeWeeksRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Byes/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Bye>>(),
            NflV3ScoresByeWeeksError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Depth Charts - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamDepthChart"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresDepthChartsAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Depth charts for all players in all NFL teams split by offensive, defensive, and special teams position groupings.
    /// </remarks>
    public Task<IReadOnlyList<TeamDepthChart>> NflV3ScoresDepthChartsAll(NflV3ScoresDepthChartsAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/DepthChartsAll"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamDepthChart>>(),
            NflV3ScoresDepthChartsAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Depth Charts - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamDepthChart"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresDepthChartsByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Depth charts for all active players NFL teams split by offensive, defensive, and special teams position groupings.
    /// </remarks>
    public Task<IReadOnlyList<TeamDepthChart>> NflV3ScoresDepthChartsByActive(NflV3ScoresDepthChartsByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/DepthCharts"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamDepthChart>>(),
            NflV3ScoresDepthChartsByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Depth Charts - by Week
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamDepthChartWeekly"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresDepthChartsByWeekError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Depth charts for active players by week in all NFL teams split by offensive, defensive, and special teams position groupings.
    /// </remarks>
    public Task<IReadOnlyList<TeamDepthChartWeekly>> NflV3ScoresDepthChartsByWeek(NflV3ScoresDepthChartsByWeekRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/DepthChartsByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamDepthChartWeekly>>(),
            NflV3ScoresDepthChartsByWeekError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Score"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresGamesByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the quarter scores and full-time score.
    /// </remarks>
    public Task<IReadOnlyList<Score>> NflV3ScoresGamesByDateFinal(NflV3ScoresGamesByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/ScoresByDateFinal/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Score>>(),
            NflV3ScoresGamesByDateFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Score"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresGamesByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes down and distance, as well as game clock. Gameday info includes referee, weather, TV channel etc.
    /// </remarks>
    public Task<IReadOnlyList<Score>> NflV3ScoresGamesByDateLiveFinal(NflV3ScoresGamesByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/ScoresByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Score>>(),
            NflV3ScoresGamesByDateLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Season [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Score"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresGamesBySeasonLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes down and distance, as well as game clock. Gameday info includes referee, weather, TV channel etc.
    /// </remarks>
    public Task<IReadOnlyList<Score>> NflV3ScoresGamesBySeasonLiveFinal(NflV3ScoresGamesBySeasonLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Scores/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Score>>(),
            NflV3ScoresGamesBySeasonLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Week [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Score"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresGamesByWeekFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, including weather, referee, infotainment odds, as well as all of the quarter scores and full-time score.
    /// </remarks>
    public Task<IReadOnlyList<Score>> NflV3ScoresGamesByWeekFinal(NflV3ScoresGamesByWeekFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/ScoresByWeekFinal/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Score>>(),
            NflV3ScoresGamesByWeekFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Week [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Score"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresGamesByWeekLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes down and distance, as well as game clock. Gameday info includes referee, weather, TV channel etc.
    /// </remarks>
    public Task<IReadOnlyList<Score>> NflV3ScoresGamesByWeekLiveFinal(NflV3ScoresGamesByWeekLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/ScoresByWeek/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Score>>(),
            NflV3ScoresGamesByWeekLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Week [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresGamesBasicByWeekFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A slimmed-down score endpoint, giving just the quarter scores and final score, for simple applications.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic>> NflV3ScoresGamesBasicByWeekFinal(NflV3ScoresGamesBasicByWeekFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/ScoresBasicFinal/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic>>(),
            NflV3ScoresGamesBasicByWeekFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Week [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresGamesBasicByWeekLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// This endpoint simply delivers the game clock and quarter and total scores live; no down and distance and no gameday info such as weather.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic>> NflV3ScoresGamesBasicByWeekLiveFinal(NflV3ScoresGamesBasicByWeekLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/ScoresBasic/{season}/{week}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("week", request.Week),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic>>(),
            NflV3ScoresGamesBasicByWeekLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<News>> NflV3ScoresNews(NflV3ScoresNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/News"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3ScoresNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<News>> NflV3ScoresNewsByDate(NflV3ScoresNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/NewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3ScoresNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// News - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresNewsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Basic RotoBaller news feed, with limited stories available - usually 0-1 stories per day. Ideal for test purposes.
    /// </remarks>
    public Task<IReadOnlyList<News>> NflV3ScoresNewsByTeam(NflV3ScoresNewsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/NewsByTeam/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3ScoresNewsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerDetailsAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all NFL players in our database.
    /// </remarks>
    public Task<IReadOnlyList<Player>> NflV3ScoresPlayerDetailsAll(NflV3ScoresPlayerDetailsAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Players"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player>>(),
            NflV3ScoresPlayerDetailsAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Free Agents
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerDetailsByFreeAgentsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available NFL free agents unattached to a team.
    /// </remarks>
    public Task<IReadOnlyList<Player>> NflV3ScoresPlayerDetailsByFreeAgents(NflV3ScoresPlayerDetailsByFreeAgentsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/FreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player>>(),
            NflV3ScoresPlayerDetailsByFreeAgentsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Rookie Draft Year
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerDetailsByRookieDraftYearError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available NFL players by a specified draft year.
    /// </remarks>
    public Task<IReadOnlyList<Player>> NflV3ScoresPlayerDetailsByRookieDraftYear(NflV3ScoresPlayerDetailsByRookieDraftYearRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Rookies/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player>>(),
            NflV3ScoresPlayerDetailsByRookieDraftYearError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerDetailsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available NFL players by team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerDetail>> NflV3ScoresPlayerDetailsByTeam(NflV3ScoresPlayerDetailsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Players/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerDetail>>(),
            NflV3ScoresPlayerDetailsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Game Logs - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerGameLogsBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Specify a season, a player, and number of games (either an integer or &lt;code&gt;all&lt;/code&gt;) to see all of their box score logs. Refreshed after their most recent game is complete.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame>> NflV3ScoresPlayerGameLogsBySeason(NflV3ScoresPlayerGameLogsBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/TeamGameStatsBySeason/{season}/{teamid}/{numberofgames}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("season", request.Season),
                new TemplateParam("teamid", request.Teamid),
                new TemplateParam("numberofgames", request.Numberofgames),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame>>(),
            NflV3ScoresPlayerGameLogsBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player profiles include basic biographical information, position, college, and current team (if attached to a team.) This returns all players.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic>> NflV3ScoresPlayerProfilesAll(NflV3ScoresPlayerProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/PlayersByAvailable"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic>>(),
            NflV3ScoresPlayerProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Free Agent
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerProfilesByFreeAgentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player profiles include basic biographical information, position, college, and current team (if attached to a team.) This returns all free agents not currently attached to a team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic>> NflV3ScoresPlayerProfilesByFreeAgent(NflV3ScoresPlayerProfilesByFreeAgentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/PlayersByFreeAgents"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic>>(),
            NflV3ScoresPlayerProfilesByFreeAgentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Rookie Draft Year
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerProfilesByRookieDraftYearError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Player profiles include basic biographical information, position, college, and current team (if attached to a team.) Specify a year parameter to receive all player profiles from that rookie draft year.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic>> NflV3ScoresPlayerProfilesByRookieDraftYear(NflV3ScoresPlayerProfilesByRookieDraftYearRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/PlayersByRookieDraftYear/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic>>(),
            NflV3ScoresPlayerProfilesByRookieDraftYearError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresPlayerProfilesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Roster information for a given team. Player profiles include basic biographical information, position, college, and current team (if attached to a team.) Specify a team tricode parameter to receive all players currently on that team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic>> NflV3ScoresPlayerProfilesByTeam(NflV3ScoresPlayerProfilesByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/PlayersBasic/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic>>(),
            NflV3ScoresPlayerProfilesByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Referees
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Referee"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresRefereesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns referees with name, numbers, position (e.g. FJ for Field Judge), college, and years of experience.
    /// </remarks>
    public Task<IReadOnlyList<Referee>> NflV3ScoresReferees(NflV3ScoresRefereesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Referees"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Referee>>(),
            NflV3ScoresRefereesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Schedule"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), weather conditions, and broadcast information.
    /// </remarks>
    public Task<IReadOnlyList<Schedule>> NflV3ScoresSchedules(NflV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Schedules/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Schedule>>(),
            NflV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresSchedulesBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<IReadOnlyList<ScheduleBasic>> NflV3ScoresSchedulesBasic(NflV3ScoresSchedulesBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/SchedulesBasic/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasic>>(),
            NflV3ScoresSchedulesBasicError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Scores by Week Simulation
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Score"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresScoresByWeekSimulationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets simulated live scores of NFL games, covering the Conference Championship games on January 21, 2018.
    /// </remarks>
    public Task<IReadOnlyList<Score>> NflV3ScoresScoresByWeekSimulation(NflV3ScoresScoresByWeekSimulationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/SimulatedScores/{numberofplays}"),
            [new TemplateParam("format", request.Format), new TemplateParam("numberofplays", request.Numberofplays)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Score>>(),
            NflV3ScoresScoresByWeekSimulationError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="int"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresSeasonCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the current NFL season. This value changes at the start of the new NFL league year. NFL seasons run across two calendar years; the league year is the one in which it starts, not ends (that is, a season starting in 2023 and ending in 2024 will have the league year of 2023.)
    /// </remarks>
    public Task<int?> NflV3ScoresSeasonCurrent(NflV3ScoresSeasonCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/CurrentSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<int?>(),
            NflV3ScoresSeasonCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Last Completed
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="int"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresSeasonLastCompletedError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the most recently completed NFL season. This value changes immediately after the Super Bowl. NFL seasons run across two calendar years; the league year is the one in which it starts, not ends (that is, a season starting in 2023 and ending in 2024 will have the league year of 2023.)
    /// </remarks>
    public Task<int?> NflV3ScoresSeasonLastCompleted(NflV3ScoresSeasonLastCompletedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/LastCompletedSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<int?>(),
            NflV3ScoresSeasonLastCompletedError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Season - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="int"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresSeasonUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Year of the current NFL season, if we are in the mid-season. If we are in the off-season, then year of the next upcoming season. This value changes immediately after the Super Bowl. NFL seasons run across two calendar years; the league year is the one in which it starts, not ends (that is, a season starting in 2023 and ending in 2024 will have the league year of 2023.)
    /// </remarks>
    public Task<int?> NflV3ScoresSeasonUpcoming(NflV3ScoresSeasonUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/UpcomingSeason"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<int?>(),
            NflV3ScoresSeasonUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Stadiums
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Stadium"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresStadiumsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all stadiums in the NFL with capacity, surface, latitude/longitude, city and state (and, where applicable, country.)
    /// </remarks>
    public Task<IReadOnlyList<Stadium>> NflV3ScoresStadiums(NflV3ScoresStadiumsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Stadiums"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Stadium>>(),
            NflV3ScoresStadiumsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Standing"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresStandingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Includes regular season standings in division and conference, from which postseason seeding can be derived.
    /// </remarks>
    public Task<IReadOnlyList<Standing>> NflV3ScoresStandings(NflV3ScoresStandingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Standings/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Standing>>(),
            NflV3ScoresStandingsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresTeamGameStatsLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for a given team's game in a given week, during the game and with final stats after it ends.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame>> NflV3ScoresTeamGameStatsLiveFinal(NflV3ScoresTeamGameStatsLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/TeamGameStats/{season}/{week}"),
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
            NflV3ScoresTeamGameStatsLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresTeamProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, colors, coaching and scheme info. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<Team>> NflV3ScoresTeamProfilesAll(NflV3ScoresTeamProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/AllTeams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team>>(),
            NflV3ScoresTeamProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresTeamProfilesByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, colors, coaching and scheme info. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the teams currently active in the league.
    /// </remarks>
    public Task<IReadOnlyList<Team>> NflV3ScoresTeamProfilesByActive(NflV3ScoresTeamProfilesByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Teams"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team>>(),
            NflV3ScoresTeamProfilesByActiveError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresTeamProfilesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, colors, coaching and scheme info. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the active teams for a given season.
    /// </remarks>
    public Task<IReadOnlyList<Team>> NflV3ScoresTeamProfilesBySeason(NflV3ScoresTeamProfilesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Teams/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team>>(),
            NflV3ScoresTeamProfilesBySeasonError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles (Basic) - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresTeamProfilesBasicAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The most basic top-line team information, such as team name and city, conference and division, stadium ID, coach info, and team colors. Returns all teams regardless of current active status.
    /// </remarks>
    public Task<IReadOnlyList<TeamBasic>> NflV3ScoresTeamProfilesBasicAll(NflV3ScoresTeamProfilesBasicAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/TeamsBasic"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamBasic>>(),
            NflV3ScoresTeamProfilesBasicAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamSeason"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresTeamSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<IReadOnlyList<TeamSeason>> NflV3ScoresTeamSeasonStats(NflV3ScoresTeamSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/TeamSeasonStats/{season}"),
            [new TemplateParam("format", request.Format), new TemplateParam("season", request.Season)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamSeason>>(),
            NflV3ScoresTeamSeasonStatsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Timeframes
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Timeframe"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresTimeframesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Timeframes for the NFL refer to current weeks, season status etc.
    /// </remarks>
    public Task<IReadOnlyList<Timeframe>> NflV3ScoresTimeframes(NflV3ScoresTimeframesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/Timeframes/{type}"),
            [new TemplateParam("format", request.Format), new TemplateParam("type", request.Type)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Timeframe>>(),
            NflV3ScoresTimeframesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Transactions - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Transaction"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresTransactionsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Includes a list of transactions for a given date, with type (e.g. trade, injury listing, assignment) and a brief note.
    /// </remarks>
    public Task<IReadOnlyList<Transaction>> NflV3ScoresTransactionsByDate(NflV3ScoresTransactionsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/TransactionsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Transaction>>(),
            NflV3ScoresTransactionsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Week - Current
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="int"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresWeekCurrentError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Number of the current week of the NFL season. This value usually changes on Tuesday nights or Wednesday mornings at midnight ET but in the rare case of a rescheduled or overseas game with a non-standard gameday this could change.
    /// </remarks>
    public Task<int?> NflV3ScoresWeekCurrent(NflV3ScoresWeekCurrentRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/CurrentWeek"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<int?>(),
            NflV3ScoresWeekCurrentError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Week - Last Completed
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="int"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresWeekLastCompletedError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Number of the last completed week of the NFL season. This value usually changes on Tuesday nights or Wednesday mornings at midnight ET but in the rare case of a rescheduled or overseas game with a non-standard gameday this could change.
    /// </remarks>
    public Task<int?> NflV3ScoresWeekLastCompleted(NflV3ScoresWeekLastCompletedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/LastCompletedWeek"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<int?>(),
            NflV3ScoresWeekLastCompletedError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Week - Upcoming
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="int"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3ScoresWeekUpcomingError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Number of the next upcoming week of the NFL season. This value usually changes on Tuesday nights or Wednesday mornings at midnight ET but in the rare case of a rescheduled or overseas game with a non-standard gameday this could change.
    /// </remarks>
    public Task<int?> NflV3ScoresWeekUpcoming(NflV3ScoresWeekUpcomingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/scores/{format}/UpcomingWeek"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<int?>(),
            NflV3ScoresWeekUpcomingError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
