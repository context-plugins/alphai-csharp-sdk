using System.Net.Http;
using Alphaai.Api;
using Alphaai.Core;
using Alphaai.Core.Configuration;
using Alphaai.Core.Logging;
using Alphaai.Core.Models;

namespace Alphaai;

/// <summary>
/// Operations tagged calendar across 2 of this provider's published API definitions: alphaai-openapi.yml, alphaai-rest-openapi.yaml. Each path carries the servers of the definition it was published in., Operations tagged coverage across 2 of this provider's published API definitions: alphaai-openapi.yml, alphaai-rest-openapi.yaml. Each path carries the servers of the definition it was published in., Operations tagged news across 2 of this provider's published API definitions: alphaai-openapi.yml, alphaai-rest-openapi.yaml. Each path carries the servers of the definition it was published in., Operations tagged radar across 2 of this provider's published API definitions: alphaai-openapi.yml, alphaai-rest-openapi.yaml. Each path carries the servers of the definition it was published in., Operations tagged stories across 2 of this provider's published API definitions: alphaai-openapi.yml, alphaai-rest-openapi.yaml. Each path carries the servers of the definition it was published in., Operations tagged symbols across 2 of this provider's published API definitions: alphaai-openapi.yml, alphaai-rest-openapi.yaml. Each path carries the servers of the definition it was published in.
/// </summary>
public sealed class AlphaaiClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AlphaaiClient(HttpClient httpClient, AlphaaiClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AlphaaiClient/1.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("ALPHAAI_LOG"),
            "AlphaaiClient",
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

    public WellKnown WellKnown => field ??= new WellKnown(_rawClient, _server);

    /// <summary>
    /// Scheduled US macro releases (FOMC, CPI, jobs, GDP, PCE…).
    /// </summary>
    public Calendar Calendar => field ??= new Calendar(_rawClient, _server, _auth);

    /// <summary>
    /// What each data source holds — from when, how dense, with which caveats.
    /// </summary>
    public CoverageApi CoverageApi => field ??= new CoverageApi(_rawClient, _server, _auth);

    /// <summary>
    /// Relevance-scored, ticker-linked news.
    /// </summary>
    public News News => field ??= new News(_rawClient, _server, _auth);

    public OAuth OAuth => field ??= new OAuth(_rawClient, _server);

    /// <summary>
    /// Descriptive news activity and supporting headlines.
    /// </summary>
    public Radar Radar => field ??= new Radar(_rawClient, _server, _auth);

    /// <summary>
    /// Market events covered by two or more publishers, summarised from their sources.
    /// </summary>
    public Stories Stories => field ??= new Stories(_rawClient, _server, _auth);

    /// <summary>
    /// Active equity, crypto, and foreign symbols (tickers).
    /// </summary>
    public Symbols Symbols => field ??= new Symbols(_rawClient, _server, _auth);
}
