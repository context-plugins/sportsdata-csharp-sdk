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
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="fightid">The unique ID of this fight. &lt;br&gt; Examples: &lt;code&gt;1100&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FightBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3StatsFightBasicFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Simple fight information, such as the number of rounds, the clock etc., delivered after the fight only.
    /// </remarks>
    public Task<FightBasic> MmaV3StatsFightBasicFinal(Format format,
        string fightid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/stats/{format}/FightBasicFinal/{fightid}"),
            [new TemplateParam("format", format), new TemplateParam("fightid", fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightBasic>(),
            MmaV3StatsFightBasicFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fight (Basic) [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="fightid">The unique ID of this fight. &lt;br&gt; Examples: &lt;code&gt;1100&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FightBasic"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3StatsFightBasicLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Simple fight information, such as the number of rounds, the clock etc., delivered live and after the fight.
    /// </remarks>
    public Task<FightBasic> MmaV3StatsFightBasicLiveFinal(Format format,
        string fightid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/stats/{format}/FightBasic/{fightid}"),
            [new TemplateParam("format", format), new TemplateParam("fightid", fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightBasic>(),
            MmaV3StatsFightBasicLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fight [Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="fightid">The unique ID of this fight. &lt;br&gt; Examples: &lt;code&gt;1100&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FightDetail"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3StatsFightFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Statistical, round-by-round data for a given FightId, delivered after the fight ends.
    /// </remarks>
    public Task<FightDetail> MmaV3StatsFightFinal(Format format,
        string fightid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/stats/{format}/FightFinal/{fightid}"),
            [new TemplateParam("format", format), new TemplateParam("fightid", fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightDetail>(),
            MmaV3StatsFightFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);

    /// <summary>
    /// Fight [Live &amp; Final]
    /// </summary>
    /// <param name="format">Desired response format. Valid entries are &lt;code&gt;JSON&lt;/code&gt; or &lt;code&gt;XML&lt;/code&gt;.</param>
    /// <param name="fightid">The unique ID of this fight. &lt;br&gt; Examples: &lt;code&gt;1100&lt;/code&gt;, etc.</param>
    /// <param name="requestOptions">Per-request options, such as an overriding log level for this call</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="FightDetail"/> instance.</returns>
    /// <exception cref="SdkException{TResult}"> of <see cref="MmaV3StatsFightLiveFinalError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Statistical, round-by-round data for a given FightId, delivered round-by-round and confirmed post-fight.
    /// </remarks>
    public Task<FightDetail> MmaV3StatsFightLiveFinal(Format format,
        string fightid,
        RequestOptions? requestOptions = null,
        CancellationToken ct = default) =>
        _rawClient.Execute(_server.Default("/v3/mma/stats/{format}/Fight/{fightid}"),
            [new TemplateParam("format", format), new TemplateParam("fightid", fightid)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<FightDetail>(),
            MmaV3StatsFightLiveFinalErrorResponse.Instance,
            [new AuthSchemeAny(_auth.ApiKeyHeader, _auth.ApiKeyQuery)],
            requestOptions,
            ct);
}
