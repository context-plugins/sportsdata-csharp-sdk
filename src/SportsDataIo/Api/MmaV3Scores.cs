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
using SportsDataIo.Requests.MmaV3Scores;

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
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3ScoresEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns all fights that will take place within a given EventId (fight card.)
    /// </remarks>
    public Task<EventDetail> MmaV3ScoresEvent(MmaV3ScoresEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/scores/{format}/Event/{eventid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventid", request.Eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventDetail>(),
            MmaV3ScoresEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="EventDetail"/> of <see cref="MmaV3ScoresEventError"/> instance.</returns>
    /// <remarks>
    /// Returns all fights that will take place within a given EventId (fight card.)
    /// </remarks>
    public Task<ApiResult<EventDetail, MmaV3ScoresEventError>> MmaV3ScoresEventAsResult(MmaV3ScoresEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/scores/{format}/Event/{eventid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("eventid", request.Eventid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventDetail>(),
            MmaV3ScoresEventError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fighter Profile - By Fighter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="Fighter"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3ScoresFighterProfileByFighterError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// An individual fighter profile.
    /// </remarks>
    public Task<Fighter> MmaV3ScoresFighterProfileByFighter(MmaV3ScoresFighterProfileByFighterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/scores/{format}/Fighter/{fighterid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fighterid", request.Fighterid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Fighter>(),
            MmaV3ScoresFighterProfileByFighterError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fighter Profile - By Fighter
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="Fighter"/> of <see cref="MmaV3ScoresFighterProfileByFighterError"/> instance.</returns>
    /// <remarks>
    /// An individual fighter profile.
    /// </remarks>
    public Task<ApiResult<Fighter, MmaV3ScoresFighterProfileByFighterError>> MmaV3ScoresFighterProfileByFighterAsResult(MmaV3ScoresFighterProfileByFighterRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/scores/{format}/Fighter/{fighterid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fighterid", request.Fighterid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<Fighter>(),
            MmaV3ScoresFighterProfileByFighterError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fighter Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Fighter"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3ScoresFighterProfilesAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all fighters with their basic biographical information and career records.
    /// </remarks>
    public Task<IReadOnlyList<Fighter>> MmaV3ScoresFighterProfilesAll(MmaV3ScoresFighterProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/scores/{format}/Fighters"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Fighter>>(),
            MmaV3ScoresFighterProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fighter Profiles - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Fighter"/> of <see cref="MmaV3ScoresFighterProfilesAllError"/> instance.</returns>
    /// <remarks>
    /// A list of all fighters with their basic biographical information and career records.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Fighter>, MmaV3ScoresFighterProfilesAllError>> MmaV3ScoresFighterProfilesAllAsResult(MmaV3ScoresFighterProfilesAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/scores/{format}/Fighters"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Fighter>>(),
            MmaV3ScoresFighterProfilesAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fighter Profiles (Basic) - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FighterBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3ScoresFighterProfilesBasicAllError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A stripped-down list of all fighters with basic profile information, ideal for simple applications.
    /// </remarks>
    public Task<IReadOnlyList<FighterBasic>> MmaV3ScoresFighterProfilesBasicAll(MmaV3ScoresFighterProfilesBasicAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/scores/{format}/FightersBasic"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FighterBasic>>(),
            MmaV3ScoresFighterProfilesBasicAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fighter Profiles (Basic) - All
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="FighterBasic"/> of <see cref="MmaV3ScoresFighterProfilesBasicAllError"/> instance.</returns>
    /// <remarks>
    /// A stripped-down list of all fighters with basic profile information, ideal for simple applications.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<FighterBasic>, MmaV3ScoresFighterProfilesBasicAllError>> MmaV3ScoresFighterProfilesBasicAllAsResult(MmaV3ScoresFighterProfilesBasicAllRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/scores/{format}/FightersBasic"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<FighterBasic>>(),
            MmaV3ScoresFighterProfilesBasicAllError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leagues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="League"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3ScoresLeaguesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all leagues (currently this returns just UFC.)
    /// </remarks>
    public Task<IReadOnlyList<League>> MmaV3ScoresLeagues(MmaV3ScoresLeaguesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/scores/{format}/Leagues"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<League>>(),
            MmaV3ScoresLeaguesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Leagues
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="League"/> of <see cref="MmaV3ScoresLeaguesError"/> instance.</returns>
    /// <remarks>
    /// A list of all leagues (currently this returns just UFC.)
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<League>, MmaV3ScoresLeaguesError>> MmaV3ScoresLeaguesAsResult(MmaV3ScoresLeaguesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/scores/{format}/Leagues"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<League>>(),
            MmaV3ScoresLeaguesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Event"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3ScoresSchedulesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// A list of all upcoming Events, from which the Fights can be discovered.
    /// </remarks>
    public Task<IReadOnlyList<Event>> MmaV3ScoresSchedules(MmaV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/scores/{format}/Schedule/{league}/{season}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("league", request.League),
                new TemplateParam("season", request.Season),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Event>>(),
            MmaV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Schedules
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Event"/> of <see cref="MmaV3ScoresSchedulesError"/> instance.</returns>
    /// <remarks>
    /// A list of all upcoming Events, from which the Fights can be discovered.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<Event>, MmaV3ScoresSchedulesError>> MmaV3ScoresSchedulesAsResult(MmaV3ScoresSchedulesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/scores/{format}/Schedule/{league}/{season}"),
            [
                new TemplateParam("format", request.Format),
                new TemplateParam("league", request.League),
                new TemplateParam("season", request.Season),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Event>>(),
            MmaV3ScoresSchedulesError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
