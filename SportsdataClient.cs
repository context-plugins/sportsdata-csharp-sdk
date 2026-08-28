using System.Net.Http;
using SportsData.Api;
using SportsData.Core;
using SportsData.Core.Logging;
using SportsData.Core.Models;

namespace SportsData;

/// <summary>
/// CBB API - OpenAPI 3.1 Specification, CFB API - OpenAPI 3.1 Specification, CWBB API - OpenAPI 3.1 Specification, GOLF API - OpenAPI 3.1 Specification, MLB API - OpenAPI 3.1 Specification, MMA API - OpenAPI 3.1 Specification, NASCAR API - OpenAPI 3.1 Specification, NBA API - OpenAPI 3.1 Specification, NFL API - OpenAPI 3.1 Specification, NHL API - OpenAPI 3.1 Specification, SOCCER API - OpenAPI 3.1 Specification, WNBA API - OpenAPI 3.1 Specification
/// </summary>
public sealed class SportsDataClient
{
    public SportsDataClient(HttpClient httpClient, SportsDataClientOptions options)
    {
        var server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory =
            new HeadersFactory([new HeaderParam("User-Agent", "SportsDataClient/1.0 CSharp"),
                    new HeaderParam("X-APIMatic-Lang", "CSharp"),
                    new HeaderParam("X-APIMatic-Package-Version", "1.0"),
                    new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
                    new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
                    new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime)]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry);
        var httpLogger = new HttpLogger(options.Logging, "SportsDataClient");
        var rawClient =
            new RawClient(httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks);
        var auth = new AuthSchemes(options);
        CbbV3Odds = new CbbV3Odds(rawClient, server, auth);
        CbbV3Scores = new CbbV3Scores(rawClient, server, auth);
        CbbV3Stats = new CbbV3Stats(rawClient, server, auth);
        CfbV3Odds = new CfbV3Odds(rawClient, server, auth);
        CfbV3Scores = new CfbV3Scores(rawClient, server, auth);
        CfbV3Stats = new CfbV3Stats(rawClient, server, auth);
        CwbbV3Scores = new CwbbV3Scores(rawClient, server, auth);
        GolfV2 = new GolfV2(rawClient, server, auth);
        GolfV3Headshots = new GolfV3Headshots(rawClient, server, auth);
        GolfV3Odds = new GolfV3Odds(rawClient, server, auth);
        GolfV3RotoBallerPremiumNews = new GolfV3RotoBallerPremiumNews(rawClient, server, auth);
        MlbV3Headshots = new MlbV3Headshots(rawClient, server, auth);
        MlbV3Odds = new MlbV3Odds(rawClient, server, auth);
        MlbV3PlayByPlay = new MlbV3PlayByPlay(rawClient, server, auth);
        MlbV3Projections = new MlbV3Projections(rawClient, server, auth);
        MlbV3RotoBallerPremiumNews = new MlbV3RotoBallerPremiumNews(rawClient, server, auth);
        MlbV3Scores = new MlbV3Scores(rawClient, server, auth);
        MlbV3Stats = new MlbV3Stats(rawClient, server, auth);
        MmaV3Odds = new MmaV3Odds(rawClient, server, auth);
        MmaV3Scores = new MmaV3Scores(rawClient, server, auth);
        MmaV3Stats = new MmaV3Stats(rawClient, server, auth);
        NascarV2 = new NascarV2(rawClient, server, auth);
        NascarV3Odds = new NascarV3Odds(rawClient, server, auth);
        NbaV3Headshots = new NbaV3Headshots(rawClient, server, auth);
        NbaV3Odds = new NbaV3Odds(rawClient, server, auth);
        NbaV3PlayByPlay = new NbaV3PlayByPlay(rawClient, server, auth);
        NbaV3Projections = new NbaV3Projections(rawClient, server, auth);
        NbaV3RotoBallerPremiumNews = new NbaV3RotoBallerPremiumNews(rawClient, server, auth);
        NbaV3Scores = new NbaV3Scores(rawClient, server, auth);
        NbaV3Stats = new NbaV3Stats(rawClient, server, auth);
        NflV3Headshots = new NflV3Headshots(rawClient, server, auth);
        NflV3Odds = new NflV3Odds(rawClient, server, auth);
        NflV3PlayByPlay = new NflV3PlayByPlay(rawClient, server, auth);
        NflV3Projections = new NflV3Projections(rawClient, server, auth);
        NflV3RotoBallerPremiumNews = new NflV3RotoBallerPremiumNews(rawClient, server, auth);
        NflV3Scores = new NflV3Scores(rawClient, server, auth);
        NflV3Stats = new NflV3Stats(rawClient, server, auth);
        NhlV3Headshots = new NhlV3Headshots(rawClient, server, auth);
        NhlV3Odds = new NhlV3Odds(rawClient, server, auth);
        NhlV3PlayByPlay = new NhlV3PlayByPlay(rawClient, server, auth);
        NhlV3Projections = new NhlV3Projections(rawClient, server, auth);
        NhlV3RotoBallerPremiumNews = new NhlV3RotoBallerPremiumNews(rawClient, server, auth);
        NhlV3Scores = new NhlV3Scores(rawClient, server, auth);
        NhlV3Stats = new NhlV3Stats(rawClient, server, auth);
        SoccerV4Headshots = new SoccerV4Headshots(rawClient, server, auth);
        SoccerV4Odds = new SoccerV4Odds(rawClient, server, auth);
        SoccerV4Projections = new SoccerV4Projections(rawClient, server, auth);
        SoccerV4Scores = new SoccerV4Scores(rawClient, server, auth);
        SoccerV4Stats = new SoccerV4Stats(rawClient, server, auth);
        WnbaV3Scores = new WnbaV3Scores(rawClient, server, auth);
    }

    public CbbV3Odds CbbV3Odds { get; }

    public CbbV3Scores CbbV3Scores { get; }

    public CbbV3Stats CbbV3Stats { get; }

    public CfbV3Odds CfbV3Odds { get; }

    public CfbV3Scores CfbV3Scores { get; }

    public CfbV3Stats CfbV3Stats { get; }

    public CwbbV3Scores CwbbV3Scores { get; }

    public GolfV2 GolfV2 { get; }

    public GolfV3Headshots GolfV3Headshots { get; }

    public GolfV3Odds GolfV3Odds { get; }

    public GolfV3RotoBallerPremiumNews GolfV3RotoBallerPremiumNews { get; }

    public MlbV3Headshots MlbV3Headshots { get; }

    public MlbV3Odds MlbV3Odds { get; }

    public MlbV3PlayByPlay MlbV3PlayByPlay { get; }

    public MlbV3Projections MlbV3Projections { get; }

    public MlbV3RotoBallerPremiumNews MlbV3RotoBallerPremiumNews { get; }

    public MlbV3Scores MlbV3Scores { get; }

    public MlbV3Stats MlbV3Stats { get; }

    public MmaV3Odds MmaV3Odds { get; }

    public MmaV3Scores MmaV3Scores { get; }

    public MmaV3Stats MmaV3Stats { get; }

    public NascarV2 NascarV2 { get; }

    public NascarV3Odds NascarV3Odds { get; }

    public NbaV3Headshots NbaV3Headshots { get; }

    public NbaV3Odds NbaV3Odds { get; }

    public NbaV3PlayByPlay NbaV3PlayByPlay { get; }

    public NbaV3Projections NbaV3Projections { get; }

    public NbaV3RotoBallerPremiumNews NbaV3RotoBallerPremiumNews { get; }

    public NbaV3Scores NbaV3Scores { get; }

    public NbaV3Stats NbaV3Stats { get; }

    public NflV3Headshots NflV3Headshots { get; }

    public NflV3Odds NflV3Odds { get; }

    public NflV3PlayByPlay NflV3PlayByPlay { get; }

    public NflV3Projections NflV3Projections { get; }

    public NflV3RotoBallerPremiumNews NflV3RotoBallerPremiumNews { get; }

    public NflV3Scores NflV3Scores { get; }

    public NflV3Stats NflV3Stats { get; }

    public NhlV3Headshots NhlV3Headshots { get; }

    public NhlV3Odds NhlV3Odds { get; }

    public NhlV3PlayByPlay NhlV3PlayByPlay { get; }

    public NhlV3Projections NhlV3Projections { get; }

    public NhlV3RotoBallerPremiumNews NhlV3RotoBallerPremiumNews { get; }

    public NhlV3Scores NhlV3Scores { get; }

    public NhlV3Stats NhlV3Stats { get; }

    public SoccerV4Headshots SoccerV4Headshots { get; }

    public SoccerV4Odds SoccerV4Odds { get; }

    public SoccerV4Projections SoccerV4Projections { get; }

    public SoccerV4Scores SoccerV4Scores { get; }

    public SoccerV4Stats SoccerV4Stats { get; }

    public WnbaV3Scores WnbaV3Scores { get; }
}
