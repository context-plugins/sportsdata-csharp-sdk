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
using SportsDataIo.Requests.SoccerV4Scores;

namespace SportsDataIo.Api;

public sealed class SoccerV4Scores
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SoccerV4Scores(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Areas (Countries)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Area"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresAreasCountriesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of countries, continents etc. for finding their respective competitions.
    /// </remarks>
    public Task<IReadOnlyList<Area>> SoccerV4ScoresAreasCountries(SoccerV4ScoresAreasCountriesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/Areas"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Area>>(),
            SoccerV4ScoresAreasCountriesError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Competitions (Leagues)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Competition"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresCompetitionsLeaguesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all competitions (leagues, cups etc.) and their associated countries or areas.
    /// </remarks>
    public Task<IReadOnlyList<Competition>> SoccerV4ScoresCompetitionsLeagues(SoccerV4ScoresCompetitionsLeaguesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/Competitions"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Competition>>(),
            SoccerV4ScoresCompetitionsLeaguesError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Competition [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CompetitionDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresGamesByCompetitionLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes half and score info, delivered by competition.
    /// </remarks>
    public Task<CompetitionDetail> SoccerV4ScoresGamesByCompetitionLiveFinal(SoccerV4ScoresGamesByCompetitionLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/CompetitionDetails/{competition}"),
            [new TemplateParam("format", request.Format), new TemplateParam("competition", request.Competition)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CompetitionDetail>(),
            SoccerV4ScoresGamesByCompetitionLiveFinalError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game17"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresGamesByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info, as well as half and full-time score, delivered post-game.
    /// </remarks>
    public Task<IReadOnlyList<Game17>> SoccerV4ScoresGamesByDateFinal(SoccerV4ScoresGamesByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/GamesByDateFinal/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game17>>(),
            SoccerV4ScoresGamesByDateFinalError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Game17"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresGamesByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game. Live data includes half and score info. Gameday info includes weather, TV channel etc
    /// </remarks>
    public Task<IReadOnlyList<Game17>> SoccerV4ScoresGamesByDateLiveFinal(SoccerV4ScoresGamesByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/GamesByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Game17>>(),
            SoccerV4ScoresGamesByDateLiveFinalError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic7"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresGamesBasicByDateFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// The most top-line full-time information, ideal for basic applications, called by competition and date, delivered post-game.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic7>> SoccerV4ScoresGamesBasicByDateFinal(SoccerV4ScoresGamesBasicByDateFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/ScoresBasicFinal/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic7>>(),
            SoccerV4ScoresGamesBasicByDateFinalError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Games (Basic) - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScoreBasic7"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresGamesBasicByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full scores and gameday info delivered live and post-game, called by date and competition.
    /// </remarks>
    public Task<IReadOnlyList<ScoreBasic7>> SoccerV4ScoresGamesBasicByDateLiveFinal(SoccerV4ScoresGamesBasicByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/ScoresBasic/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScoreBasic7>>(),
            SoccerV4ScoresGamesBasicByDateLiveFinalError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Memberships - by Active
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Membership"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresMembershipsByActiveError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Players currently active on teams within a specified competition.
    /// </remarks>
    public Task<IReadOnlyList<Membership>> SoccerV4ScoresMembershipsByActive(SoccerV4ScoresMembershipsByActiveRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/ActiveMemberships/{competition}"),
            [new TemplateParam("format", request.Format), new TemplateParam("competition", request.Competition)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Membership>>(),
            SoccerV4ScoresMembershipsByActiveError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Memberships - by Canceled
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CanceledMembership"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresMembershipsByCanceledError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Memberships (players' membership of a team) that have since been revoked by our system.
    /// </remarks>
    public Task<CanceledMembership> SoccerV4ScoresMembershipsByCanceled(SoccerV4ScoresMembershipsByCanceledRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/CanceledMemberships"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CanceledMembership>(),
            SoccerV4ScoresMembershipsByCanceledError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Memberships - by Recently Changed
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Membership"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresMembershipsByRecentlyChangedError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all recently changed memberships (e.g. player transfers, releases) for a given competition, called by number of days ago.
    /// </remarks>
    public Task<IReadOnlyList<Membership>> SoccerV4ScoresMembershipsByRecentlyChanged(SoccerV4ScoresMembershipsByRecentlyChangedRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/RecentlyChangedMemberships/{competition}/{days}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("days", request.Days),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Membership>>(),
            SoccerV4ScoresMembershipsByRecentlyChangedError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Memberships Historical - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Membership"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresMembershipsHistoricalByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Historical memberships of a team, i.e. players who were once on the roster but have since left.
    /// </remarks>
    public Task<IReadOnlyList<Membership>> SoccerV4ScoresMembershipsHistoricalByTeam(SoccerV4ScoresMembershipsHistoricalByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/HistoricalMembershipsByTeam/{competition}/{teamid}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("teamid", request.Teamid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Membership>>(),
            SoccerV4ScoresMembershipsHistoricalByTeamError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Details - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Player7"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresPlayerDetailsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full player bio and details, including injury notes, for all available players by team.
    /// </remarks>
    public Task<IReadOnlyList<Player7>> SoccerV4ScoresPlayerDetailsByTeam(SoccerV4ScoresPlayerDetailsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/PlayersByTeam/{competition}/{teamid}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("teamid", request.Teamid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Player7>>(),
            SoccerV4ScoresPlayerDetailsByTeamError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Player Profiles - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="PlayerBasic6"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresPlayerProfilesByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Roster information for a given team. Player profiles include basic biographical information, position, etc. Specify a TeamId parameter to receive all players currently on that team.
    /// </remarks>
    public Task<IReadOnlyList<PlayerBasic6>> SoccerV4ScoresPlayerProfilesByTeam(SoccerV4ScoresPlayerProfilesByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/PlayersByTeamBasic/{competition}/{teamid}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("teamid", request.Teamid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<PlayerBasic6>>(),
            SoccerV4ScoresPlayerProfilesByTeamError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Round"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Home and away teams, date and time, season type and week etc. are included. Also includes gameday information. This includes full stadium information (capacity, lat/long, surface etc.), top-line betting information (spread, moneyline, total), weather conditions, and broadcast information.
    /// </remarks>
    public Task<IReadOnlyList<Round>> SoccerV4ScoresSchedules(SoccerV4ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/Schedule/{competition}/{season}"),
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
            SoccerV4ScoresSchedulesError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules (Basic)
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="ScheduleBasic7"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresSchedulesBasicError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A lightweight schedule endpoint without gameday information. Home and away teams, the date and time of the game, and season type, week etc. are included. Ideal for the most basic information required to build a schedule.
    /// </remarks>
    public Task<IReadOnlyList<ScheduleBasic7>> SoccerV4ScoresSchedulesBasic(SoccerV4ScoresSchedulesBasicRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/SchedulesBasic/{competition}/{season}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("season", request.Season),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<ScheduleBasic7>>(),
            SoccerV4ScoresSchedulesBasicError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Standings
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Round"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresStandingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Includes regular season standings in a given league or tournament and season.
    /// </remarks>
    public Task<IReadOnlyList<Round>> SoccerV4ScoresStandings(SoccerV4ScoresStandingsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/Standings/{competition}/{season}"),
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
            SoccerV4ScoresStandingsError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Game Stats - by Date [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="TeamGame7"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresTeamGameStatsByDateLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns the box score statistical record team-wide (aggregated from all players) for all games on a given date within a competition, both live and post-game.
    /// </remarks>
    public Task<IReadOnlyList<TeamGame7>> SoccerV4ScoresTeamGameStatsByDateLiveFinal(SoccerV4ScoresTeamGameStatsByDateLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/TeamGameStatsByDate/{competition}/{date}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("date", request.Date),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<TeamGame7>>(),
            SoccerV4ScoresTeamGameStatsByDateLiveFinalError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Competition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Team8"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresTeamProfilesByCompetitionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the teams ever associated with a competition; use Team Profiles - by Season for just the current ones.
    /// </remarks>
    public Task<IReadOnlyList<Team8>> SoccerV4ScoresTeamProfilesByCompetition(SoccerV4ScoresTeamProfilesByCompetitionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/Teams/{competition}"),
            [new TemplateParam("format", request.Format), new TemplateParam("competition", request.Competition)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Team8>>(),
            SoccerV4ScoresTeamProfilesByCompetitionError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Profiles - by Season
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SeasonTeam"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresTeamProfilesBySeasonError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Full team information: team name and city, conference and division, and colors. Also contains basic fantasy info such as IDs as well as full stadium data. This endpoint returns the teams currently associated with a competition's active season; use Team Profiles - by Competition for all-time (e.g. teams since relegated from the EPL.)
    /// </remarks>
    public Task<IReadOnlyList<SeasonTeam>> SoccerV4ScoresTeamProfilesBySeason(SoccerV4ScoresTeamProfilesBySeasonRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/SeasonTeams/{competition}/{seasonid}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("competition", request.Competition),
                new TemplateParam("seasonid", request.Seasonid),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SeasonTeam>>(),
            SoccerV4ScoresTeamProfilesBySeasonError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Team Season Stats
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Round"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresTeamSeasonStatsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all season-long stats (i.e. the season total, not each individual game record) for all teams (aggregated from all players) for a given season.
    /// </remarks>
    public Task<IReadOnlyList<Round>> SoccerV4ScoresTeamSeasonStats(SoccerV4ScoresTeamSeasonStatsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/TeamSeasonStats/{competition}/{season}"),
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
            SoccerV4ScoresTeamSeasonStatsError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Venues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Venue"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="SoccerV4ScoresVenuesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Stadium information from across the world
    /// </remarks>
    public Task<IReadOnlyList<Venue>> SoccerV4ScoresVenues(SoccerV4ScoresVenuesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v4/soccer/scores/{format}/Venues"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Venue>>(),
            SoccerV4ScoresVenuesError.Response,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            cancellationToken);
}
