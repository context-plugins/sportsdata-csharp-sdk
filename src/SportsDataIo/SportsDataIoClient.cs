using System.Net.Http;
using SportsDataIo.Api;
using SportsDataIo.Core;
using SportsDataIo.Core.Configuration;
using SportsDataIo.Core.Logging;
using SportsDataIo.Core.Models;

namespace SportsDataIo;

/// <summary>
/// NFL API - OpenAPI 3.1 Specification, NBA API - OpenAPI 3.1 Specification, MLB API - OpenAPI 3.1 Specification, NHL API - OpenAPI 3.1 Specification, CFB API - OpenAPI 3.1 Specification, CBB API - OpenAPI 3.1 Specification, WNBA API - OpenAPI 3.1 Specification, CWBB API - OpenAPI 3.1 Specification, SOCCER API - OpenAPI 3.1 Specification, GOLF API - OpenAPI 3.1 Specification, NASCAR API - OpenAPI 3.1 Specification, MMA API - OpenAPI 3.1 Specification
/// </summary>
public sealed class SportsDataIoClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public SportsDataIoClient(HttpClient httpClient, SportsDataIoClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "SportsDataIoClient/1.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("SPORTS_DATA_IO_LOG"),
            "SportsDataIoClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public CbbV3Odds CbbV3Odds => field ??= new CbbV3Odds(_rawClient, _server, _auth);

    public CbbV3Scores CbbV3Scores => field ??= new CbbV3Scores(_rawClient, _server, _auth);

    public CbbV3Stats CbbV3Stats => field ??= new CbbV3Stats(_rawClient, _server, _auth);

    public CfbV3Odds CfbV3Odds => field ??= new CfbV3Odds(_rawClient, _server, _auth);

    public CfbV3Scores CfbV3Scores => field ??= new CfbV3Scores(_rawClient, _server, _auth);

    public CfbV3Stats CfbV3Stats => field ??= new CfbV3Stats(_rawClient, _server, _auth);

    public CwbbV3Scores CwbbV3Scores => field ??= new CwbbV3Scores(_rawClient, _server, _auth);

    public GolfV2 GolfV2 => field ??= new GolfV2(_rawClient, _server, _auth);

    public GolfV3Headshots GolfV3Headshots => field ??= new GolfV3Headshots(_rawClient, _server, _auth);

    public GolfV3Odds GolfV3Odds => field ??= new GolfV3Odds(_rawClient, _server, _auth);

    public GolfV3RotoBallerPremiumNews GolfV3RotoBallerPremiumNews =>
        field ??= new GolfV3RotoBallerPremiumNews(_rawClient, _server, _auth);

    public MlbV3Headshots MlbV3Headshots => field ??= new MlbV3Headshots(_rawClient, _server, _auth);

    public MlbV3Odds MlbV3Odds => field ??= new MlbV3Odds(_rawClient, _server, _auth);

    public MlbV3PlayByPlay MlbV3PlayByPlay => field ??= new MlbV3PlayByPlay(_rawClient, _server, _auth);

    public MlbV3Projections MlbV3Projections => field ??= new MlbV3Projections(_rawClient, _server, _auth);

    public MlbV3RotoBallerPremiumNews MlbV3RotoBallerPremiumNews =>
        field ??= new MlbV3RotoBallerPremiumNews(_rawClient, _server, _auth);

    public MlbV3Scores MlbV3Scores => field ??= new MlbV3Scores(_rawClient, _server, _auth);

    public MlbV3Stats MlbV3Stats => field ??= new MlbV3Stats(_rawClient, _server, _auth);

    public MmaV3Odds MmaV3Odds => field ??= new MmaV3Odds(_rawClient, _server, _auth);

    public MmaV3Scores MmaV3Scores => field ??= new MmaV3Scores(_rawClient, _server, _auth);

    public MmaV3Stats MmaV3Stats => field ??= new MmaV3Stats(_rawClient, _server, _auth);

    public NascarV2 NascarV2 => field ??= new NascarV2(_rawClient, _server, _auth);

    public NascarV3Odds NascarV3Odds => field ??= new NascarV3Odds(_rawClient, _server, _auth);

    public NbaV3Headshots NbaV3Headshots => field ??= new NbaV3Headshots(_rawClient, _server, _auth);

    public NbaV3Odds NbaV3Odds => field ??= new NbaV3Odds(_rawClient, _server, _auth);

    public NbaV3PlayByPlay NbaV3PlayByPlay => field ??= new NbaV3PlayByPlay(_rawClient, _server, _auth);

    public NbaV3Projections NbaV3Projections => field ??= new NbaV3Projections(_rawClient, _server, _auth);

    public NbaV3RotoBallerPremiumNews NbaV3RotoBallerPremiumNews =>
        field ??= new NbaV3RotoBallerPremiumNews(_rawClient, _server, _auth);

    public NbaV3Scores NbaV3Scores => field ??= new NbaV3Scores(_rawClient, _server, _auth);

    public NbaV3Stats NbaV3Stats => field ??= new NbaV3Stats(_rawClient, _server, _auth);

    public NflV3Headshots NflV3Headshots => field ??= new NflV3Headshots(_rawClient, _server, _auth);

    public NflV3Odds NflV3Odds => field ??= new NflV3Odds(_rawClient, _server, _auth);

    public NflV3PlayByPlay NflV3PlayByPlay => field ??= new NflV3PlayByPlay(_rawClient, _server, _auth);

    public NflV3Projections NflV3Projections => field ??= new NflV3Projections(_rawClient, _server, _auth);

    public NflV3RotoBallerPremiumNews NflV3RotoBallerPremiumNews =>
        field ??= new NflV3RotoBallerPremiumNews(_rawClient, _server, _auth);

    public NflV3Scores NflV3Scores => field ??= new NflV3Scores(_rawClient, _server, _auth);

    public NflV3Stats NflV3Stats => field ??= new NflV3Stats(_rawClient, _server, _auth);

    public NhlV3Headshots NhlV3Headshots => field ??= new NhlV3Headshots(_rawClient, _server, _auth);

    public NhlV3Odds NhlV3Odds => field ??= new NhlV3Odds(_rawClient, _server, _auth);

    public NhlV3PlayByPlay NhlV3PlayByPlay => field ??= new NhlV3PlayByPlay(_rawClient, _server, _auth);

    public NhlV3Projections NhlV3Projections => field ??= new NhlV3Projections(_rawClient, _server, _auth);

    public NhlV3RotoBallerPremiumNews NhlV3RotoBallerPremiumNews =>
        field ??= new NhlV3RotoBallerPremiumNews(_rawClient, _server, _auth);

    public NhlV3Scores NhlV3Scores => field ??= new NhlV3Scores(_rawClient, _server, _auth);

    public NhlV3Stats NhlV3Stats => field ??= new NhlV3Stats(_rawClient, _server, _auth);

    public SoccerV4Headshots SoccerV4Headshots => field ??= new SoccerV4Headshots(_rawClient, _server, _auth);

    public SoccerV4Odds SoccerV4Odds => field ??= new SoccerV4Odds(_rawClient, _server, _auth);

    public SoccerV4Projections SoccerV4Projections => field ??= new SoccerV4Projections(_rawClient, _server, _auth);

    public SoccerV4Scores SoccerV4Scores => field ??= new SoccerV4Scores(_rawClient, _server, _auth);

    public SoccerV4Stats SoccerV4Stats => field ??= new SoccerV4Stats(_rawClient, _server, _auth);

    public WnbaV3Scores WnbaV3Scores => field ??= new WnbaV3Scores(_rawClient, _server, _auth);
}
