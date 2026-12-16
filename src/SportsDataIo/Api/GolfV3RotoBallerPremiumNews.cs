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
using SportsDataIo.Requests.GolfV3RotoBallerPremiumNews;

namespace SportsDataIo.Api;

public sealed class GolfV3RotoBallerPremiumNews
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal GolfV3RotoBallerPremiumNews(RawClient rawClient, Server server, AuthSchemes auth)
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
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3NewsRotoballerPremiumNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail.
    /// </remarks>
    public Task<IReadOnlyList<NewsGolfApi>> GolfV3NewsRotoballerPremiumNews(GolfV3NewsRotoballerPremiumNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/news-rotoballer/{format}/RotoBallerPremiumNews"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsGolfApi>>(),
            GolfV3NewsRotoballerPremiumNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsGolfApi"/> of <see cref="GolfV3NewsRotoballerPremiumNewsError"/> instance.</returns>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsGolfApi>, GolfV3NewsRotoballerPremiumNewsError>> GolfV3NewsRotoballerPremiumNewsAsResult(GolfV3NewsRotoballerPremiumNewsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/news-rotoballer/{format}/RotoBallerPremiumNews"),
            [new TemplateParam("format", request.Format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsGolfApi>>(),
            GolfV3NewsRotoballerPremiumNewsError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsGolfApi"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GolfV3NewsRotoballerPremiumNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by date.
    /// </remarks>
    public Task<IReadOnlyList<NewsGolfApi>> GolfV3NewsRotoballerPremiumNewsByDate(GolfV3NewsRotoballerPremiumNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/golf/news-rotoballer/{format}/RotoBallerPremiumNewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsGolfApi>>(),
            GolfV3NewsRotoballerPremiumNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Premium News - by Date
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="NewsGolfApi"/> of <see cref="GolfV3NewsRotoballerPremiumNewsByDateError"/> instance.</returns>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by date.
    /// </remarks>
    public Task<ApiResult<IReadOnlyList<NewsGolfApi>, GolfV3NewsRotoballerPremiumNewsByDateError>> GolfV3NewsRotoballerPremiumNewsByDateAsResult(GolfV3NewsRotoballerPremiumNewsByDateRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/v3/golf/news-rotoballer/{format}/RotoBallerPremiumNewsByDate/{date}"),
            [new TemplateParam("format", request.Format), new TemplateParam("date", request.Date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<NewsGolfApi>>(),
            GolfV3NewsRotoballerPremiumNewsByDateError.Response,
            AuthScheme.Any(_auth.ApiKeyHeader, _auth.ApiKeyQuery),
            requestOptions,
            cancellationToken);
}
