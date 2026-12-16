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
using SportsDataIo.Requests.NhlV3RotoBallerPremiumNews;

namespace SportsDataIo.Api;

public sealed class NhlV3RotoBallerPremiumNews
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal NhlV3RotoBallerPremiumNews(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3NewsRotoballerPremiumNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail.
    /// </remarks>
    public Task<IReadOnlyList<NewsNhlApi>> NhlV3NewsRotoballerPremiumNews(NhlV3NewsRotoballerPremiumNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/news-rotoballer/{format}/RotoBallerPremiumNews"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsNhlApi>>(),
            NhlV3NewsRotoballerPremiumNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsNhlApi"/> of <see cref="NhlV3NewsRotoballerPremiumNewsError"/> instance.</returns>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsNhlApi>, NhlV3NewsRotoballerPremiumNewsError>> NhlV3NewsRotoballerPremiumNewsAsResult(NhlV3NewsRotoballerPremiumNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/news-rotoballer/{format}/RotoBallerPremiumNews"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsNhlApi>>(),
            NhlV3NewsRotoballerPremiumNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsNhlApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="NhlV3NewsRotoballerPremiumNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by date.
    /// </remarks>
    public Task<IReadOnlyList<NewsNhlApi>> NhlV3NewsRotoballerPremiumNewsByDate(NhlV3NewsRotoballerPremiumNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/nhl/news-rotoballer/{format}/RotoBallerPremiumNewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsNhlApi>>(),
            NhlV3NewsRotoballerPremiumNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsNhlApi"/> of <see cref="NhlV3NewsRotoballerPremiumNewsByDateError"/> instance.</returns>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsNhlApi>, NhlV3NewsRotoballerPremiumNewsByDateError>> NhlV3NewsRotoballerPremiumNewsByDateAsResult(NhlV3NewsRotoballerPremiumNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/nhl/news-rotoballer/{format}/RotoBallerPremiumNewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsNhlApi>>(),
            NhlV3NewsRotoballerPremiumNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
