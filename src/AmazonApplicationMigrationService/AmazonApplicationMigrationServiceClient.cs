using System.Net.Http;
using AmazonApplicationMigrationService.Api;
using AmazonApplicationMigrationService.Core;
using AmazonApplicationMigrationService.Core.Configuration;
using AmazonApplicationMigrationService.Core.Logging;
using AmazonApplicationMigrationService.Core.Models;

namespace AmazonApplicationMigrationService;

/// <summary>
/// Generated from AWS's published Smithy model for Application Migration Service. 8 operation(s).
/// </summary>
public sealed class AmazonApplicationMigrationServiceClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonApplicationMigrationServiceClient(HttpClient httpClient,
        AmazonApplicationMigrationServiceClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonApplicationMigrationServiceClient/2020-02-26 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2020-02-26"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_APPLICATION_MIGRATION_SERVICE_LOG"),
            "AmazonApplicationMigrationServiceClient",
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

    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    public Exports Exports => field ??= new Exports(_rawClient, _server, _auth);

    public Jobs Jobs => field ??= new Jobs(_rawClient, _server, _auth);

    public Launch Launch => field ??= new Launch(_rawClient, _server, _auth);

    public LifecycleHooks LifecycleHooks => field ??= new LifecycleHooks(_rawClient, _server, _auth);

    public NetworkMigration NetworkMigration => field ??= new NetworkMigration(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Replication Replication => field ??= new Replication(_rawClient, _server, _auth);

    public SourceServers SourceServers => field ??= new SourceServers(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public VcenterClients VcenterClients => field ??= new VcenterClients(_rawClient, _server, _auth);

    public Waves Waves => field ??= new Waves(_rawClient, _server, _auth);
}
