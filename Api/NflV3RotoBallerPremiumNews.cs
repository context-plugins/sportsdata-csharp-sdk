using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Sportsdata.Core;
using Sportsdata.Core.Authentication;
using Sportsdata.Core.Exceptions;
using Sportsdata.Core.Models;
using Sportsdata.Core.Request;
using Sportsdata.Core.Response;
using Sportsdata.Errors;
using Sportsdata.Models;
using Sportsdata.Models.Enums;

namespace Sportsdata.Api;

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
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3NewsRotoballerPremiumNewsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail.
    /// </remarks>
    public Task<IReadOnlyList<News1>> NflV3NewsRotoballerPremiumNews(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNews"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News1>>(),
            NflV3NewsRotoballerPremiumNewsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Premium News - by Date
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="date">The date of the news. &lt;br&gt;Examples: &lt;code&gt;2017-JUL-31&lt;/code&gt;, &lt;code&gt;2017-SEP-01&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3NewsRotoballerPremiumNewsByDateError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by date.
    /// </remarks>
    public Task<IReadOnlyList<News1>> NflV3NewsRotoballerPremiumNewsByDate(Format format,
        string date,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNewsByDate/{date}"),
            [new TemplateParam("format", format), new TemplateParam("date", date)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News1>>(),
            NflV3NewsRotoballerPremiumNewsByDateErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Premium News - by Team
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="team">Abbreviation of the team. Example: &lt;code&gt;WAS&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="News1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="NflV3NewsRotoballerPremiumNewsByTeamError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// RotoBaller's Premium News feed, with the latest updated stories in greater detail called by team.
    /// </remarks>
    public Task<IReadOnlyList<News1>> NflV3NewsRotoballerPremiumNewsByTeam(Format format,
        string team,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/nfl/news-rotoballer/{format}/RotoBallerPremiumNewsByTeam/{team}"),
            [new TemplateParam("format", format), new TemplateParam("team", team)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<News1>>(),
            NflV3NewsRotoballerPremiumNewsByTeamErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
