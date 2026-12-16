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
using SportsDataIo.Requests.NflV3RotoBallerPremiumNews;

namespace SportsDataIo.Api;

public sealed class NflV3RotoBallerPremiumNews
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NflV3RotoBallerPremiumNews(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Premium News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3NewsRotoballerPremiumNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail.
    /// </remarks>
    public Task<IReadOnlyList<News>> NflV3NewsRotoballerPremiumNews(NflV3NewsRotoballerPremiumNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNews"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3NewsRotoballerPremiumNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> of <see cref="NflV3NewsRotoballerPremiumNewsError"/> instance.</returns>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<News>, NflV3NewsRotoballerPremiumNewsError>> NflV3NewsRotoballerPremiumNewsAsResult(NflV3NewsRotoballerPremiumNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNews"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3NewsRotoballerPremiumNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3NewsRotoballerPremiumNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by date.
    /// </remarks>
    public Task<IReadOnlyList<News>> NflV3NewsRotoballerPremiumNewsByDate(NflV3NewsRotoballerPremiumNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3NewsRotoballerPremiumNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> of <see cref="NflV3NewsRotoballerPremiumNewsByDateError"/> instance.</returns>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<News>, NflV3NewsRotoballerPremiumNewsByDateError>> NflV3NewsRotoballerPremiumNewsByDateAsResult(NflV3NewsRotoballerPremiumNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3NewsRotoballerPremiumNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NflV3NewsRotoballerPremiumNewsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by team.
    /// </remarks>
    public Task<IReadOnlyList<News>> NflV3NewsRotoballerPremiumNewsByTeam(NflV3NewsRotoballerPremiumNewsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNewsByTeam/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3NewsRotoballerPremiumNewsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News - by Team
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News"/> of <see cref="NflV3NewsRotoballerPremiumNewsByTeamError"/> instance.</returns>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by team.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<News>, NflV3NewsRotoballerPremiumNewsByTeamError>> NflV3NewsRotoballerPremiumNewsByTeamAsResult(NflV3NewsRotoballerPremiumNewsByTeamRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNewsByTeam/{team}"),
            [new TemplateParam("format", request.Format), new TemplateParam("team", request.Team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News>>(),
            NflV3NewsRotoballerPremiumNewsByTeamError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
