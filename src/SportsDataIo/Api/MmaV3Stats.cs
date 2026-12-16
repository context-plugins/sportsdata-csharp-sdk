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
using SportsDataIo.Requests.MmaV3Stats;

namespace SportsDataIo.Api;

public sealed class MmaV3Stats
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal MmaV3Stats(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Fight (Basic) [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FightBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3StatsFightBasicFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Simple fight information, such as the number of rounds, the clock etc., delivered after the fight only.
    /// </remarks>
    public Task<FightBasic> MmaV3StatsFightBasicFinal(MmaV3StatsFightBasicFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/stats/{format}/FightBasicFinal/{fightid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fightid", request.Fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightBasic>(),
            MmaV3StatsFightBasicFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fight (Basic) [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FightBasic"/> of <see cref="MmaV3StatsFightBasicFinalError"/> instance.</returns>
    /// <remarks>
    /// Simple fight information, such as the number of rounds, the clock etc., delivered after the fight only.
    /// </remarks>
    public Task<ApiResult<FightBasic, MmaV3StatsFightBasicFinalError>> MmaV3StatsFightBasicFinalAsResult(MmaV3StatsFightBasicFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/stats/{format}/FightBasicFinal/{fightid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fightid", request.Fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightBasic>(),
            MmaV3StatsFightBasicFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fight (Basic) [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FightBasic"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3StatsFightBasicLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Simple fight information, such as the number of rounds, the clock etc., delivered live and after the fight.
    /// </remarks>
    public Task<FightBasic> MmaV3StatsFightBasicLiveFinal(MmaV3StatsFightBasicLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/stats/{format}/FightBasic/{fightid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fightid", request.Fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightBasic>(),
            MmaV3StatsFightBasicLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fight (Basic) [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FightBasic"/> of <see cref="MmaV3StatsFightBasicLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Simple fight information, such as the number of rounds, the clock etc., delivered live and after the fight.
    /// </remarks>
    public Task<ApiResult<FightBasic, MmaV3StatsFightBasicLiveFinalError>> MmaV3StatsFightBasicLiveFinalAsResult(MmaV3StatsFightBasicLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/stats/{format}/FightBasic/{fightid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fightid", request.Fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightBasic>(),
            MmaV3StatsFightBasicLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fight [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FightDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3StatsFightFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Statistical, round-by-round data for a given FightId, delivered after the fight ends.
    /// </remarks>
    public Task<FightDetail> MmaV3StatsFightFinal(MmaV3StatsFightFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/stats/{format}/FightFinal/{fightid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fightid", request.Fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightDetail>(),
            MmaV3StatsFightFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fight [Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FightDetail"/> of <see cref="MmaV3StatsFightFinalError"/> instance.</returns>
    /// <remarks>
    /// Statistical, round-by-round data for a given FightId, delivered after the fight ends.
    /// </remarks>
    public Task<ApiResult<FightDetail, MmaV3StatsFightFinalError>> MmaV3StatsFightFinalAsResult(MmaV3StatsFightFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/stats/{format}/FightFinal/{fightid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fightid", request.Fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightDetail>(),
            MmaV3StatsFightFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fight [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FightDetail"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="MmaV3StatsFightLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Statistical, round-by-round data for a given FightId, delivered round-by-round and confirmed post-fight.
    /// </remarks>
    public Task<FightDetail> MmaV3StatsFightLiveFinal(MmaV3StatsFightLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/mma/stats/{format}/Fight/{fightid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fightid", request.Fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightDetail>(),
            MmaV3StatsFightLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Fight [Live &amp; Final]
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="FightDetail"/> of <see cref="MmaV3StatsFightLiveFinalError"/> instance.</returns>
    /// <remarks>
    /// Statistical, round-by-round data for a given FightId, delivered round-by-round and confirmed post-fight.
    /// </remarks>
    public Task<ApiResult<FightDetail, MmaV3StatsFightLiveFinalError>> MmaV3StatsFightLiveFinalAsResult(MmaV3StatsFightLiveFinalRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/mma/stats/{format}/Fight/{fightid}"),
            [new TemplateParam("format", request.Format), new TemplateParam("fightid", request.Fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightDetail>(),
            MmaV3StatsFightLiveFinalError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
