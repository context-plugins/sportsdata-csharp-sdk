using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SportsData.Core;
using SportsData.Core.Authentication;
using SportsData.Core.Exceptions;
using SportsData.Core.Models;
using SportsData.Core.Request;
using SportsData.Core.Response;
using SportsData.Errors;
using SportsData.Models;
using SportsData.Models.Enums;

namespace SportsData.Api;

public sealed class SoccerV4Headshots
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal SoccerV4Headshots(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Headshots
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="Headshot1"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="SoccerV4HeadshotsHeadshotsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// USA Today/IMAGN cropped action headshots for all active MLS players only, delivered shortly after the season starts.
    /// </remarks>
    public Task<IReadOnlyList<Headshot1>> SoccerV4HeadshotsHeadshots(Format format,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v4/soccer/headshots/{format}/Headshots"),
            [new TemplateParam("format", format)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<Headshot1>>(),
            SoccerV4HeadshotsHeadshotsErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
