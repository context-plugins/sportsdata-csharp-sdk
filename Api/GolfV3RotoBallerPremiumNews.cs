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
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV3NewsRotoballerPremiumNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail.
    /// </remarks>
    public Task<IReadOnlyList<News2>> GolfV3NewsRotoballerPremiumNews(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/golf/news-rotoballer/{format}/RotoBallerPremiumNews"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News2>>(),
            GolfV3NewsRotoballerPremiumNewsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Premium News - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the news. &lt;br&gt;Examples: &lt;code&gt;2021-JAN-06&lt;/code&gt;, &lt;code&gt;2021-JAN-31&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News2"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="GolfV3NewsRotoballerPremiumNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by date.
    /// </remarks>
    public Task<IReadOnlyList<News2>> GolfV3NewsRotoballerPremiumNewsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/golf/news-rotoballer/{format}/RotoBallerPremiumNewsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News2>>(),
            GolfV3NewsRotoballerPremiumNewsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
